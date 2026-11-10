namespace ForecastingCreditorDefaultBackend.Models;

public class CalculationHistory : BaseModel
{
    public Guid RateId { get; set; }
    public Rate Rate { get; set; } = null!;
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public decimal RequestedAmount { get; set; }
    public int TermMonths { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal TotalPayment { get; set; }
    public decimal Overpayment { get; set; }
}