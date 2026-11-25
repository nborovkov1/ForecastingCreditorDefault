namespace ForecastingCreditorDefaultBackend.Models.DTOs;

public class CalculationHistoryItemDto
{
    public Guid Id { get; set; }
    public DateTime CalculatedAt { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string RateTitle { get; set; } = string.Empty;
    public decimal AnnualInterestRate { get; set; }
    public decimal RequestedAmount { get; set; }
    public int TermMonths { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal TotalPayment { get; set; }
    public decimal Overpayment { get; set; }
}