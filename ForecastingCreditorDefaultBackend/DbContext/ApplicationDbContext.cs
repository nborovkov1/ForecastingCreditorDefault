using Microsoft.EntityFrameworkCore;
using ForecastingCreditorDefaultBackend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ForecastingCreditorDefaultBackend.DbContext
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Bank> Banks => Set<Bank>();
        public DbSet<Rate> Rates => Set<Rate>();
        public DbSet<CalculationHistory> CalculationHistories => Set<CalculationHistory>();
        public DbSet<Borrower> Borrowers => Set<Borrower>();
        public DbSet<FinancialProfile> FinancialProfiles => Set<FinancialProfile>();
        public DbSet<CreditHistory> CreditHistories => Set<CreditHistory>();
        public DbSet<ScoringPrediction> ScoringPredictions => Set<ScoringPrediction>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            foreach (var property in builder.Model.GetEntityTypes()
                     .SelectMany(t => t.GetProperties())
                     .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }

            builder.Entity<Borrower>()
                .HasOne(b => b.User)
                .WithOne(u => u.BorrowerProfile)
                .HasForeignKey<Borrower>(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Borrower>()
                .HasIndex(b => b.UserId)
                .IsUnique();

            builder.Entity<Borrower>()
                .HasIndex(b => b.PassportNumber)
                .IsUnique();

            builder.Entity<Borrower>()
                .HasIndex(b => b.Snils)
                .IsUnique();

            builder.Entity<FinancialProfile>()
                .HasOne(fp => fp.Borrower)
                .WithOne(b => b.FinancialProfile)
                .HasForeignKey<FinancialProfile>(fp => fp.BorrowerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<FinancialProfile>()
                .HasIndex(fp => fp.BorrowerId)
                .IsUnique();

            builder.Entity<CreditHistory>()
                .HasOne(ch => ch.Borrower)
                .WithMany(b => b.CreditHistories)
                .HasForeignKey(ch => ch.BorrowerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ScoringPrediction>()
                .HasOne(sp => sp.Borrower)
                .WithMany(b => b.ScoringPredictions)
                .HasForeignKey(sp => sp.BorrowerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ScoringPrediction>()
                .Property(sp => sp.ExplainabilityFactorsJson)
                .HasColumnType("jsonb");

            builder.Entity<Bank>()
                .HasIndex(b => b.Bic)
                .IsUnique();

            builder.Entity<Rate>()
                .HasOne(r => r.Bank)
                .WithMany(b => b.Rates)
                .HasForeignKey(r => r.BankId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CalculationHistory>()
                .HasOne(ch => ch.Rate)
                .WithMany(r => r.CalculationHistories)
                .HasForeignKey(ch => ch.RateId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CalculationHistory>()
                .HasOne(ch => ch.User)
                .WithMany(u => u.Calculations)
                .HasForeignKey(ch => ch.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}