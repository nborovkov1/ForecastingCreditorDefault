using ForecastingCreditorDefaultBackend.Models;
using Microsoft.AspNetCore.Identity;

namespace ForecastingCreditorDefaultBackend.Services;

public static class DbInitializer
{
    public static async Task SeedRolesAndSupervisorAsync(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Инициализация системных ролей
        string[] roles = ["Supervisor", "Admin", "Borrower"];

        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new ApplicationRole
                {
                    Id = Guid.NewGuid(),
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant()
                });
            }
        }

        var supervisorEmail = configuration["Supervisor:Email"] ?? "supervisor@system.local";
        var supervisorPassword = configuration["Supervisor:Password"] ?? "SupervisorPass2026!";

        var supervisorUser = await userManager.FindByEmailAsync(supervisorEmail);

        if (supervisorUser is null)
        {
            supervisorUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = supervisorEmail,
                Email = supervisorEmail,
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Supervisor",
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(supervisorUser, supervisorPassword);

            if (createResult.Succeeded)
            {
                await userManager.AddToRolesAsync(supervisorUser, ["Supervisor", "Admin"]);
            }
            else
            {
                var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Не удалось создать Supervisor: {errors}");
            }
        }
    }
}