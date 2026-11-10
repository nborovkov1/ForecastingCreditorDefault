using ForecastingCreditorDefaultBackend.DbContext;
using ForecastingCreditorDefaultBackend.Models.DTOs;
using ForecastingCreditorDefaultBackend.Models;
using ForecastingCreditorDefaultBackend.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecastingCreditorDefaultBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly ITokenService _tokenService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _context = context;
        _tokenService = tokenService;
    }

    [HttpPost("register-borrower")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterBorrower([FromBody] RegisterBorrowerDto dto)
    {
        // 1. Проверка уникальности Email, Паспорта и СНИЛС
        if (await _userManager.FindByEmailAsync(dto.Email) is not null)
        {
            return BadRequest(new { Message = "Пользователь с таким Email уже зарегистрирован." });
        }

        var isPassportTaken = await _context.Borrowers.AnyAsync(b => b.PassportNumber == dto.PassportNumber);
        if (isPassportTaken)
        {
            return BadRequest(new { Message = "Заёмщик с указанным номером паспорта уже существует." });
        }

        var isSnilsTaken = await _context.Borrowers.AnyAsync(b => b.Snils == dto.Snils);
        if (isSnilsTaken)
        {
            return BadRequest(new { Message = "Заёмщик с указанным СНИЛС уже существует." });
        }

        // 2. Атомарное создание пользователя и профиля заёмщика
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                CreatedAt = DateTime.UtcNow
            };

            var userResult = await _userManager.CreateAsync(user, dto.Password);
            if (!userResult.Succeeded)
            {
                return BadRequest(userResult.Errors);
            }

            var borrower = new Borrower
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                BirthDate = DateTime.SpecifyKind(dto.BirthDate, DateTimeKind.Utc),
                PassportNumber = dto.PassportNumber,
                Snils = dto.Snils,
                CreatedAt = DateTime.UtcNow
            };

            _context.Borrowers.Add(borrower);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            var token = await _tokenService.GenerateJwtTokenAsync(user, borrower.Id);

            return Ok(new AuthResponseDto
            {
                Token = token,
                UserId = user.Id,
                BorrowerId = borrower.Id,
                Email = user.Email,
                FullName = $"{user.LastName} {user.FirstName}"
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Ошибка при регистрации", Details = ex.Message });
        }
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            return Unauthorized(new { Message = "Неверный Email или пароль." });
        }

        var borrower = await _context.Borrowers.FirstOrDefaultAsync(b => b.UserId == user.Id);
        if (borrower is null)
        {
            return BadRequest(new { Message = "Профиль заёмщика для данной учетной записи не найден." });
        }

        var token = await _tokenService.GenerateJwtTokenAsync(user, borrower.Id);

        return Ok(new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            BorrowerId = borrower.Id,
            Email = user.Email ?? string.Empty,
            FullName = $"{user.LastName} {user.FirstName}"
        });
    }
}