using ForecastingCreditorDefaultBackend.Models.Consts;

namespace ForecastingCreditorDefaultBackend.Models;

public class Rate : BaseModel
{
    public Guid BankId { get; set; }
    public Bank Bank { get; set; } = null!;
    public required string Title { get; set; }
    public LoanType LoanType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public decimal BaseInterestRate { get; set; }
    public bool IsCollateralRequired { get; set; }
    public ICollection<CalculationHistory> CalculationHistories { get; set; } = [];
}