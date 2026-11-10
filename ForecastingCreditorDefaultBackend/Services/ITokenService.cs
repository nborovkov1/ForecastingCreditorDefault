using ForecastingCreditorDefaultBackend.Models;

namespace ForecastingCreditorDefaultBackend.Services;

public interface ITokenService
{
    Task<string> GenerateJwtTokenAsync(ApplicationUser user, Guid? borrowerId = null);
}