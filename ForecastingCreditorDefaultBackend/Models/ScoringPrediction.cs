using ForecastingCreditorDefaultBackend.Models.Consts;

namespace ForecastingCreditorDefaultBackend.Models;

public class ScoringPrediction : BaseModel
{
    public Guid BorrowerId { get; set; }
    public Borrower Borrower { get; set; } = null!;
    public double DefaultProbability { get; set; }
    public int Score { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public DecisionStatus Decision { get; set; }
    public string ModelName { get; set; } = "Default-Predictor";
    public string ModelVersion { get; set; } = "1.0.0";
    public string? ExplainabilityFactorsJson { get; set; }
}