namespace ForecastingCreditorDefaultBackend.Models.DTOs;

public class CreditForecastResponseDto
{
    public Guid BorrowerId { get; set; }
    public string BorrowerFullName { get; set; } = string.Empty;
    public int BorrowerAge { get; set; }
    public decimal RequestedAmount { get; set; }
    public int TermMonths { get; set; }
    public List<BankOfferForecastDto> Offers { get; set; } = [];
}