using System.ComponentModel.DataAnnotations;

namespace ForecastingCreditorDefaultBackend.Models.DTOs;

public class RegisterBorrowerDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public DateTime BirthDate { get; set; }

    [Required]
    public string PassportNumber { get; set; } = string.Empty;

    [Required]
    public string Snils { get; set; } = string.Empty;
}