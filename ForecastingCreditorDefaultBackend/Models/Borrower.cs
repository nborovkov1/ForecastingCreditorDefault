namespace ForecastingCreditorDefaultBackend.Models;

public class Borrower : BaseModel
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public required string PassportNumber { get; set; }
    public required string Snils { get; set; }
    public FinancialProfile? FinancialProfile { get; set; }
    public ICollection<CreditHistory> CreditHistories { get; set; } = [];
    public ICollection<ScoringPrediction> ScoringPredictions { get; set; } = [];
}