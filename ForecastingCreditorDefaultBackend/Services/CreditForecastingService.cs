using ForecastingCreditorDefaultBackend.DbContext;
using ForecastingCreditorDefaultBackend.Models;
using ForecastingCreditorDefaultBackend.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ForecastingCreditorDefaultBackend.Services;

public class CreditForecastingService : ICreditForecastingService
{
    private readonly ApplicationDbContext _context;

    public CreditForecastingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CreditForecastResponseDto> CalculateForecastAsync(Guid borrowerId, CreditForecastRequestDto request)
    {
        var borrower = await _context.Borrowers
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == borrowerId)
            ?? throw new KeyNotFoundException("Профиль заёмщика не найден.");

        // Расчет возраста заёмщика
        var today = DateTime.UtcNow;
        var age = today.Year - borrower.BirthDate.Year;
        if (borrower.BirthDate.Date > today.AddYears(-age)) age--;

        // Загрузка подходящих тарифов активных банков
        var ratesQuery = _context.Rates
            .Include(r => r.Bank)
            .Where(r => r.Bank.IsActive);

        if (request.RateId.HasValue)
        {
            ratesQuery = ratesQuery.Where(r => r.Id == request.RateId.Value);
        }
        else
        {
            ratesQuery = ratesQuery.Where(r =>
                request.RequestedAmount >= r.MinAmount &&
                request.RequestedAmount <= r.MaxAmount &&
                request.TermMonths >= r.MinTermMonths &&
                request.TermMonths <= r.MaxTermMonths);

            if (request.LoanType.HasValue)
            {
                ratesQuery = ratesQuery.Where(r => r.LoanType == request.LoanType.Value);
            }
        }

        var rates = await ratesQuery.ToListAsync();
        if (rates.Count == 0)
        {
            throw new InvalidOperationException("Подходящие под указанную сумму или срок банковские тарифы не найдены.");
        }

        var offers = new List<BankOfferForecastDto>();
        var historyRecords = new List<CalculationHistory>();

        foreach (var rate in rates)
        {
            if (request.RateId.HasValue)
            {
                if (request.RequestedAmount < rate.MinAmount || request.RequestedAmount > rate.MaxAmount)
                    throw new InvalidOperationException($"Сумма для тарифа «{rate.Title}» должна быть от {rate.MinAmount:N0} до {rate.MaxAmount:N0}.");

                if (request.TermMonths < rate.MinTermMonths || request.TermMonths > rate.MaxTermMonths)
                    throw new InvalidOperationException($"Срок для тарифа «{rate.Title}» должен быть от {rate.MinTermMonths} до {rate.MaxTermMonths} мес.");
            }

            var monthlyPayment = CalculateAnnuityPayment(request.RequestedAmount, rate.BaseInterestRate, request.TermMonths);
            var totalPayment = Math.Round(monthlyPayment * request.TermMonths, 2);
            var overpayment = Math.Round(totalPayment - request.RequestedAmount, 2);

            var totalMonthlyDebt = request.CurrentMonthlyDebtPayments + monthlyPayment;
            var pti = Math.Round((totalMonthlyDebt / request.MonthlyIncome) * 100m, 2);

            var pd = CalculateDefaultProbability(
                age,
                pti,
                request.CreditHistoryDelinquencies,
                request.TermMonths,
                rate.BaseInterestRate,
                rate.IsCollateralRequired);

            var (riskLevel, isApproved, reason) = EvaluateDecision(age, pti, pd, request.CreditHistoryDelinquencies, rate.IsCollateralRequired);

            offers.Add(new BankOfferForecastDto
            {
                BankId = rate.BankId,
                BankName = rate.Bank.Name,
                RateId = rate.Id,
                RateTitle = rate.Title,
                LoanType = rate.LoanType,
                IsCollateralRequired = rate.IsCollateralRequired,
                AnnualInterestRate = rate.BaseInterestRate,
                MonthlyPayment = monthlyPayment,
                TotalPayment = totalPayment,
                Overpayment = overpayment,
                PaymentToIncomeRatio = pti,
                DefaultProbability = pd,
                RiskLevel = riskLevel,
                IsApproved = isApproved,
                DecisionReason = reason
            });

            // Подготовка записи для сохранения в историю расчетов
            historyRecords.Add(new CalculationHistory
            {
                Id = Guid.NewGuid(),
                RateId = rate.Id,
                UserId = borrower.UserId,
                RequestedAmount = request.RequestedAmount,
                TermMonths = request.TermMonths,
                MonthlyPayment = monthlyPayment,
                TotalPayment = totalPayment,
                Overpayment = overpayment,
                CreatedAt = DateTime.UtcNow
            });
        }

        // Сохраняем историю расчетов в PostgreSQL
        if (historyRecords.Count > 0)
        {
            await _context.CalculationHistories.AddRangeAsync(historyRecords);
            await _context.SaveChangesAsync();
        }

        return new CreditForecastResponseDto
        {
            BorrowerId = borrower.Id,
            BorrowerFullName = $"{borrower.User.LastName} {borrower.User.FirstName}",
            BorrowerAge = age,
            RequestedAmount = request.RequestedAmount,
            TermMonths = request.TermMonths,
            Offers = offers.OrderBy(o => o.DefaultProbability).ToList()
        };
    }

    public async Task<List<CalculationHistoryItemDto>> GetUserHistoryAsync(Guid userId)
    {
        return await _context.CalculationHistories
            .Include(h => h.Rate)
            .ThenInclude(r => r.Bank)
            .Where(h => h.UserId == userId)
            .OrderByDescending(h => h.CreatedAt)
            .Select(h => new CalculationHistoryItemDto
            {
                Id = h.Id,
                CalculatedAt = h.CreatedAt,
                BankName = h.Rate.Bank.Name,
                RateTitle = h.Rate.Title,
                AnnualInterestRate = h.Rate.BaseInterestRate,
                RequestedAmount = h.RequestedAmount,
                TermMonths = h.TermMonths,
                MonthlyPayment = h.MonthlyPayment,
                TotalPayment = h.TotalPayment,
                Overpayment = h.Overpayment
            })
            .ToListAsync();
    }

    private static decimal CalculateAnnuityPayment(decimal amount, decimal annualRate, int months)
    {
        if (annualRate <= 0)
            return Math.Round(amount / months, 2);

        double monthlyRate = (double)(annualRate / 12m / 100m);
        double factor = Math.Pow(1 + monthlyRate, months);
        double payment = (double)amount * (monthlyRate * factor) / (factor - 1);

        return Math.Round((decimal)payment, 2);
    }

    private static decimal CalculateDefaultProbability(
        int age,
        decimal pti,
        int delinquencies,
        int termMonths,
        decimal interestRate,
        bool isCollateralRequired)
    {
        double logit = -4.2;

        if (pti > 30m) logit += (double)(pti - 30m) * 0.065;
        if (pti > 50m) logit += (double)(pti - 50m) * 0.09;

        logit += delinquencies * 0.85;

        if (age < 21) logit += 0.9;
        else if (age > 65) logit += 0.75;

        if (termMonths > 60) logit += 0.35;
        if (interestRate > 20m) logit += (double)(interestRate - 20m) * 0.04;

        if (isCollateralRequired) logit -= 0.45;

        double probability = 1.0 / (1.0 + Math.Exp(-logit));
        return Math.Round((decimal)(probability * 100.0), 2);
    }

    private static (string RiskLevel, bool IsApproved, string Reason) EvaluateDecision(
        int age,
        decimal pti,
        decimal pd,
        int delinquencies,
        bool isCollateralRequired)
    {
        if (age < 18 || age > 75)
            return ("Critical", false, "Возраст заёмщика не соответствует требованиям (допустимо 18–75 лет).");

        if (delinquencies >= 3)
            return ("Critical", false, "Отказ: критическое количество просрочек в кредитной истории.");

        if (pti > 65m)
            return ("High", false, $"Отказ: предельный показатель долговой нагрузки ({pti}% > 65%).");

        if (pd >= 25m)
            return ("High", false, $"Отказ: высокая прогнозируемая вероятность дефолта ({pd}%).");

        var collateralNote = isCollateralRequired ? " Требуется оформление залога." : string.Empty;

        if (pd >= 12m || pti > 45m)
            return ("Medium", true, $"Одобрено с повышенным уровнем риска.{collateralNote}");

        return ("Low", true, $"Одобрено на стандартных условиях: низкий риск дефолта.{collateralNote}");
    }
}