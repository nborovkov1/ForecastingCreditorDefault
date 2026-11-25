using ForecastingCreditorDefaultBackend.DbContext;
using ForecastingCreditorDefaultBackend.Models;
using ForecastingCreditorDefaultBackend.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecastingCreditorDefaultBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RatesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public RatesController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Получить список всех кредитных тарифов (с опциональной фильтрацией по банку)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<RateResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? bankId = null)
    {
        var query = _context.Rates
            .AsNoTracking()
            .Include(r => r.Bank)
            .AsQueryable();

        if (bankId.HasValue)
        {
            query = query.Where(r => r.BankId == bankId.Value);
        }

        var rates = await query
            .OrderBy(r => r.Bank.Name)
            .ThenBy(r => r.BaseInterestRate)
            .Select(r => new RateResponseDto
            {
                Id = r.Id,
                BankId = r.BankId,
                BankName = r.Bank.Name,
                Title = r.Title,
                LoanType = r.LoanType,
                MinAmount = r.MinAmount,
                MaxAmount = r.MaxAmount,
                MinTermMonths = r.MinTermMonths,
                MaxTermMonths = r.MaxTermMonths,
                BaseInterestRate = r.BaseInterestRate,
                IsCollateralRequired = r.IsCollateralRequired
            })
            .ToListAsync();

        return Ok(rates);
    }

    /// <summary>
    /// Получить тариф по ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RateResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var rate = await _context.Rates
            .AsNoTracking()
            .Include(r => r.Bank)
            .Where(r => r.Id == id)
            .Select(r => new RateResponseDto
            {
                Id = r.Id,
                BankId = r.BankId,
                BankName = r.Bank.Name,
                Title = r.Title,
                LoanType = r.LoanType,
                MinAmount = r.MinAmount,
                MaxAmount = r.MaxAmount,
                MinTermMonths = r.MinTermMonths,
                MaxTermMonths = r.MaxTermMonths,
                BaseInterestRate = r.BaseInterestRate,
                IsCollateralRequired = r.IsCollateralRequired
            })
            .FirstOrDefaultAsync();

        if (rate is null)
            return NotFound(new { Message = "Тариф не найден." });

        return Ok(rate);
    }

    /// <summary>
    /// Создать новый кредитный тариф для банка (Supervisor / Admin)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Supervisor,Admin")]
    [ProducesResponseType(typeof(RateResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateRateDto dto)
    {
        if (dto.MinAmount > dto.MaxAmount)
            return BadRequest(new { Message = "Минимальная сумма не может превышать максимальную." });

        if (dto.MinTermMonths > dto.MaxTermMonths)
            return BadRequest(new { Message = "Минимальный срок не может превышать максимальный." });

        var bank = await _context.Banks.FindAsync(dto.BankId);
        if (bank is null)
            return BadRequest(new { Message = "Указанный банк не найден." });

        var rate = new Rate
        {
            Id = Guid.NewGuid(),
            BankId = dto.BankId,
            Title = dto.Title.Trim(),
            LoanType = dto.LoanType,
            MinAmount = dto.MinAmount,
            MaxAmount = dto.MaxAmount,
            MinTermMonths = dto.MinTermMonths,
            MaxTermMonths = dto.MaxTermMonths,
            BaseInterestRate = dto.BaseInterestRate,
            IsCollateralRequired = dto.IsCollateralRequired,
            CreatedAt = DateTime.UtcNow
        };

        _context.Rates.Add(rate);
        await _context.SaveChangesAsync();

        var response = new RateResponseDto
        {
            Id = rate.Id,
            BankId = rate.BankId,
            BankName = bank.Name,
            Title = rate.Title,
            LoanType = rate.LoanType,
            MinAmount = rate.MinAmount,
            MaxAmount = rate.MaxAmount,
            MinTermMonths = rate.MinTermMonths,
            MaxTermMonths = rate.MaxTermMonths,
            BaseInterestRate = rate.BaseInterestRate,
            IsCollateralRequired = rate.IsCollateralRequired
        };

        return CreatedAtAction(nameof(GetById), new { id = rate.Id }, response);
    }

    /// <summary>
    /// Обновить параметры тарифа (Supervisor / Admin)
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Supervisor,Admin")]
    [ProducesResponseType(typeof(RateResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRateDto dto)
    {
        if (dto.MinAmount > dto.MaxAmount)
            return BadRequest(new { Message = "Минимальная сумма не может превышать максимальную." });

        if (dto.MinTermMonths > dto.MaxTermMonths)
            return BadRequest(new { Message = "Минимальный срок не может превышать максимальный." });

        var rate = await _context.Rates.Include(r => r.Bank).FirstOrDefaultAsync(r => r.Id == id);
        if (rate is null)
            return NotFound(new { Message = "Тариф не найден." });

        var bank = await _context.Banks.FindAsync(dto.BankId);
        if (bank is null)
            return BadRequest(new { Message = "Указанный банк не найден." });

        rate.BankId = dto.BankId;
        rate.Title = dto.Title.Trim();
        rate.LoanType = dto.LoanType;
        rate.MinAmount = dto.MinAmount;
        rate.MaxAmount = dto.MaxAmount;
        rate.MinTermMonths = dto.MinTermMonths;
        rate.MaxTermMonths = dto.MaxTermMonths;
        rate.BaseInterestRate = dto.BaseInterestRate;
        rate.IsCollateralRequired = dto.IsCollateralRequired;

        await _context.SaveChangesAsync();

        return Ok(new RateResponseDto
        {
            Id = rate.Id,
            BankId = rate.BankId,
            BankName = bank.Name,
            Title = rate.Title,
            LoanType = rate.LoanType,
            MinAmount = rate.MinAmount,
            MaxAmount = rate.MaxAmount,
            MinTermMonths = rate.MinTermMonths,
            MaxTermMonths = rate.MaxTermMonths,
            BaseInterestRate = rate.BaseInterestRate,
            IsCollateralRequired = rate.IsCollateralRequired
        });
    }

    /// <summary>
    /// Удалить тариф (Supervisor / Admin)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Supervisor,Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var rate = await _context.Rates.FindAsync(id);
        if (rate is null)
            return NotFound(new { Message = "Тариф не найден." });

        _context.Rates.Remove(rate);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}