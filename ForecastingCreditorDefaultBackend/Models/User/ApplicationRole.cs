using Microsoft.AspNetCore.Identity;

namespace ForecastingCreditorDefaultBackend.Models;

public class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
}