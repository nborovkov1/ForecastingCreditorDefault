using ForecastingCreditorDefaultBackend.Models.DTOs;
using ForecastingCreditorDefaultBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ForecastingCreditorDefaultBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CreditForecastController : ControllerBase
{
    private readonly ICreditForecastingService _forecastingService;

    public CreditForecastController(ICreditForecastingService forecastingService)
    {
        _forecastingService = forecastingService;
    }

    /// <summary>
    /// Расчет прогнозируемых параметров кредитования для текущего авторизованного заёмщика
    /// </summary>
    [HttpPost("calculate")]
    [Authorize(Roles = "Borrower")]
    [ProducesResponseType(typeof(CreditForecastResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CalculateForCurrentBorrower([FromBody] CreditForecastRequestDto request)
    {
        var borrowerIdClaim = User.FindFirst("borrower_id")?.Value;
        if (string.IsNullOrEmpty(borrowerIdClaim) || !Guid.TryParse(borrowerIdClaim, out var borrowerId))
        {
            return Unauthorized(new { Message = "Идентификатор заёмщика не найден в токене." });
        }

        try
        {
            var result = await _forecastingService.CalculateForecastAsync(borrowerId, request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Расчет прогнозируемых параметров кредитования для указанного заёмщика (для Supervisor / Admin)
    /// </summary>
    [HttpPost("calculate/{borrowerId:guid}")]
    [Authorize(Roles = "Supervisor,Admin")]
    [ProducesResponseType(typeof(CreditForecastResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CalculateForBorrowerById(Guid borrowerId, [FromBody] CreditForecastRequestDto request)
    {
        try
        {
            var result = await _forecastingService.CalculateForecastAsync(borrowerId, request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Получение истории расчетов текущего авторизованного пользователя
    /// </summary>
    [HttpGet("history")]
    [Authorize(Roles = "Borrower")]
    [ProducesResponseType(typeof(List<CalculationHistoryItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyCalculationHistory()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { Message = "Идентификатор пользователя не найден в токене." });
        }

        var history = await _forecastingService.GetUserHistoryAsync(userId);
        return Ok(history);
    }
}