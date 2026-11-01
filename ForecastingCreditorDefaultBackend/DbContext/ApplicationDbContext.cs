using Microsoft.EntityFrameworkCore;
using ForecastingCreditorDefaultBackend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ForecastingCreditorDefaultBackend.DbContext
{
    // Наследуемся от IdentityDbContext вместо DbContext
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}