using System.ComponentModel.DataAnnotations;
using ForecastingCreditorDefaultBackend.Models.Consts;

namespace ForecastingCreditorDefaultBackend.Models.DTOs;

// --- DTO для Банков ---

public class CreateBankDto
{
    [Required(ErrorMessage = "Название банка обязательно.")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "БИК обязателен.")]
    [StringLength(9, MinimumLength = 9, ErrorMessage = "БИК должен состоять из 9 цифр.")]
    public string Bic { get; set; } = string.Empty;

    [Required(ErrorMessage = "ИНН обязателен.")]
    [StringLength(12, MinimumLength = 10, ErrorMessage = "ИНН должен содержать от 10 до 12 цифр.")]
    public string Inn { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? LicenseNumber { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateBankDto : CreateBankDto
{
}

public class BankResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Bic { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string? LicenseNumber { get; set; }
    public bool IsActive { get; set; }
    public int RatesCount { get; set; }
}

// --- DTO для Тарифов (Ставок) ---

public class CreateRateDto
{
    [Required]
    public Guid BankId { get; set; }

    [Required(ErrorMessage = "Название тарифа обязательно.")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public LoanType LoanType { get; set; }

    [Required]
    [Range(1000, 500000000)]
    public decimal MinAmount { get; set; }

    [Required]
    [Range(1000, 500000000)]
    public decimal MaxAmount { get; set; }

    [Required]
    [Range(1, 360)]
    public int MinTermMonths { get; set; }

    [Required]
    [Range(1, 360)]
    public int MaxTermMonths { get; set; }

    [Required]
    [Range(0.01, 100)]
    public decimal BaseInterestRate { get; set; }

    public bool IsCollateralRequired { get; set; }
}

public class UpdateRateDto : CreateRateDto
{
}

public class RateResponseDto
{
    public Guid Id { get; set; }
    public Guid BankId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public LoanType LoanType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public decimal BaseInterestRate { get; set; }
    public bool IsCollateralRequired { get; set; }
}