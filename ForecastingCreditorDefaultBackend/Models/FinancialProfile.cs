using ForecastingCreditorDefaultBackend.Models.Consts;

namespace ForecastingCreditorDefaultBackend.Models;

/// <summary>
/// Финансовый профиль заемщика
/// </summary>
public class FinancialProfile : BaseModel
{
    public Guid BorrowerId { get; set; }
    public Borrower Borrower { get; set; } = null!;
    public EmploymentType EmploymentType { get; set; }
    public int TotalWorkExperienceMonths { get; set; }
    public int CurrentWorkExperienceMonths { get; set; }
    public decimal MonthlyMainIncome { get; set; }
    public decimal MonthlyAdditionalIncome { get; set; }
    public decimal MonthlyLivingExpenses { get; set; }
    public bool HasRealEstate { get; set; }
    public bool HasVehicle { get; set; }
}