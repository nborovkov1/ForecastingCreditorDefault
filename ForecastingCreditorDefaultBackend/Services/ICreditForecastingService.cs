using ForecastingCreditorDefaultBackend.Models.DTOs;

namespace ForecastingCreditorDefaultBackend.Services;

public interface ICreditForecastingService
{
    Task<CreditForecastResponseDto> CalculateForecastAsync(Guid borrowerId, CreditForecastRequestDto request);
    Task<List<CalculationHistoryItemDto>> GetUserHistoryAsync(Guid userId);
}