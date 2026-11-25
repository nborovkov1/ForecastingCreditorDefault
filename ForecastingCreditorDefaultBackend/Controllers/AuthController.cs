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
        // Проверка уникальности Email
        if (await _userManager.FindByEmailAsync(dto.Email) is not null)
        {
            return BadRequest(new { Message = "Пользователь с таким Email уже зарегистрирован." });
        }

        // Проверка уникальности Паспорта
        var isPassportTaken = await _context.Borrowers.AnyAsync(b => b.PassportNumber == dto.PassportNumber);

        if (isPassportTaken)
        {
            return BadRequest(new { Message = "Заёмщик с указанным номером паспорта уже существует." });
        }

        // Проверка уникальности СНИЛС
        var isSnilsTaken = await _context.Borrowers.AnyAsync(b => b.Snils == dto.Snils);

        if (isSnilsTaken)
        {
            return BadRequest(new { Message = "Заёмщик с указанным СНИЛС уже существует." });
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // Создание пользовател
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

            // Выдача роли Заёмщик
            var roleResult = await _userManager.AddToRoleAsync(user, "Borrower");

            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return BadRequest(roleResult.Errors);
            }

            // Создание заёмщика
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
                FullName = $"{user.LastName} {user.FirstName}",
                Roles = []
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

        // Если есть профиль заёмщика — подтягиваем его Id
        var borrower = await _context.Borrowers.FirstOrDefaultAsync(b => b.UserId == user.Id);
        var roles = await _userManager.GetRolesAsync(user);

        var token = await _tokenService.GenerateJwtTokenAsync(user, borrower?.Id);

        return Ok(new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            BorrowerId = borrower?.Id,
            Email = user.Email ?? string.Empty,
            FullName = $"{user.LastName} {user.FirstName}",
            Roles = roles
        });
    }
}