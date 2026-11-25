namespace ForecastingCreditorDefaultBackend.Models.DTOs;
using ForecastingCreditorDefaultBackend.Models.Consts;
public class BankOfferForecastDto
{
    public Guid BankId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public Guid RateId { get; set; }
    public string RateTitle { get; set; } = string.Empty;
    public LoanType LoanType { get; set; }
    public bool IsCollateralRequired { get; set; }
    public decimal AnnualInterestRate { get; set; }

    // Расчетные финансовые показатели
    public decimal MonthlyPayment { get; set; }
    public decimal TotalPayment { get; set; }
    public decimal Overpayment { get; set; }

    // Показатели риска и скоринга
    public decimal PaymentToIncomeRatio { get; set; } // ПДН (%)
    public decimal DefaultProbability { get; set; }   // Вероятность дефолта PD (%)
    public string RiskLevel { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public string DecisionReason { get; set; } = string.Empty;
}