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
public class BanksController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BanksController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Получить список всех банков
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<BankResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool onlyActive = false)
    {
        var query = _context.Banks.AsNoTracking();

        if (onlyActive)
        {
            query = query.Where(b => b.IsActive);
        }

        var banks = await query
            .OrderBy(b => b.Name)
            .Select(b => new BankResponseDto
            {
                Id = b.Id,
                Name = b.Name,
                Bic = b.Bic,
                Inn = b.Inn,
                LicenseNumber = b.LicenseNumber,
                IsActive = b.IsActive,
                RatesCount = b.Rates.Count
            })
            .ToListAsync();

        return Ok(banks);
    }

    /// <summary>
    /// Получить банк по ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BankResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var bank = await _context.Banks
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BankResponseDto
            {
                Id = b.Id,
                Name = b.Name,
                Bic = b.Bic,
                Inn = b.Inn,
                LicenseNumber = b.LicenseNumber,
                IsActive = b.IsActive,
                RatesCount = b.Rates.Count
            })
            .FirstOrDefaultAsync();

        if (bank is null)
            return NotFound(new { Message = "Банк не найден." });

        return Ok(bank);
    }

    /// <summary>
    /// Добавить новый банк (Supervisor / Admin)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Supervisor,Admin")]
    [ProducesResponseType(typeof(BankResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateBankDto dto)
    {
        if (await _context.Banks.AnyAsync(b => b.Bic == dto.Bic))
            return BadRequest(new { Message = "Банк с таким БИК уже существует." });

        if (await _context.Banks.AnyAsync(b => b.Inn == dto.Inn))
            return BadRequest(new { Message = "Банк с таким ИНН уже существует." });

        var bank = new Bank
        {
            Id = Guid.NewGuid(),
            Name = dto.Name.Trim(),
            Bic = dto.Bic.Trim(),
            Inn = dto.Inn.Trim(),
            LicenseNumber = dto.LicenseNumber?.Trim(),
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.Banks.Add(bank);
        await _context.SaveChangesAsync();

        var response = new BankResponseDto
        {
            Id = bank.Id,
            Name = bank.Name,
            Bic = bank.Bic,
            Inn = bank.Inn,
            LicenseNumber = bank.LicenseNumber,
            IsActive = bank.IsActive,
            RatesCount = 0
        };

        return CreatedAtAction(nameof(GetById), new { id = bank.Id }, response);
    }

    /// <summary>
    /// Обновить данные банка (Supervisor / Admin)
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Supervisor,Admin")]
    [ProducesResponseType(typeof(BankResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBankDto dto)
    {
        var bank = await _context.Banks.Include(b => b.Rates).FirstOrDefaultAsync(b => b.Id == id);
        if (bank is null)
            return NotFound(new { Message = "Банк не найден." });

        if (await _context.Banks.AnyAsync(b => b.Bic == dto.Bic && b.Id != id))
            return BadRequest(new { Message = "Другой банк с таким БИК уже существует." });

        if (await _context.Banks.AnyAsync(b => b.Inn == dto.Inn && b.Id != id))
            return BadRequest(new { Message = "Другой банк с таким ИНН уже существует." });

        bank.Name = dto.Name.Trim();
        bank.Bic = dto.Bic.Trim();
        bank.Inn = dto.Inn.Trim();
        bank.LicenseNumber = dto.LicenseNumber?.Trim();
        bank.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return Ok(new BankResponseDto
        {
            Id = bank.Id,
            Name = bank.Name,
            Bic = bank.Bic,
            Inn = bank.Inn,
            LicenseNumber = bank.LicenseNumber,
            IsActive = bank.IsActive,
            RatesCount = bank.Rates.Count
        });
    }

    /// <summary>
    /// Удалить банк (Supervisor / Admin)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Supervisor,Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var bank = await _context.Banks.FindAsync(id);
        if (bank is null)
            return NotFound(new { Message = "Банк не найден." });

        _context.Banks.Remove(bank);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}