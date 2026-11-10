namespace ForecastingCreditorDefaultBackend.Models;

public class CreditHistory : BaseModel
{
    public Guid BorrowerId { get; set; }
    public Borrower Borrower { get; set; } = null!;
    public int TotalLoansCount { get; set; }
    public int ActiveLoansCount { get; set; }
    public int ClosedLoansCount { get; set; }
    public decimal TotalOutstandingDebt { get; set; }
    public decimal MonthlyLoanPayments { get; set; }
    public decimal DebtToIncomeRatio { get; set; }
    public int OverdueLoansCount { get; set; }
    public int MaxOverdueDays { get; set; }
    public decimal TotalOverdueAmount { get; set; }
}