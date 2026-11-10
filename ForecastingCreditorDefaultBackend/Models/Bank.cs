namespace ForecastingCreditorDefaultBackend.Models;

public class Bank : BaseModel
{
    public required string Name { get; set; }
    public required string Bic { get; set; }
    public required string Inn { get; set; }
    public string? LicenseNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Rate> Rates { get; set; } = [];
}