using System.ComponentModel.DataAnnotations;
using ForecastingCreditorDefaultBackend.Models.Consts;

namespace ForecastingCreditorDefaultBackend.Models.DTOs;

public class CreditForecastRequestDto
{
    [Required]
    [Range(1000, 500000000, ErrorMessage = "Сумма кредита должна быть от 1 000 до 500 000 000")]
    public decimal RequestedAmount { get; set; }

    [Required]
    [Range(1, 360, ErrorMessage = "Срок кредита должен быть от 1 до 360 месяцев")]
    public int TermMonths { get; set; }

    [Required]
    [Range(1, 50000000, ErrorMessage = "Ежемесячный доход должен быть больше 0")]
    public decimal MonthlyIncome { get; set; }

    [Range(0, 50000000)]
    public decimal CurrentMonthlyDebtPayments { get; set; } = 0;

    [Range(0, 50)]
    public int CreditHistoryDelinquencies { get; set; } = 0;

    /// <summary>
    /// Опциональный фильтр по типу кредита (например, Consumer, Mortgage, Auto и т.д.)
    /// </summary>
    public LoanType? LoanType { get; set; }

    /// <summary>
    /// Опциональный ID конкретного тарифа. Если не указан — подберутся все подходящие по лимитам тарифы.
    /// </summary>
    public Guid? RateId { get; set; }
}
