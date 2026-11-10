using Microsoft.AspNetCore.Identity;

namespace ForecastingCreditorDefaultBackend.Models
{
    public class ApplicationUser: IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Borrower? BorrowerProfile { get; set; }
        public ICollection<CalculationHistory> Calculations { get; set; } = [];
    }
}
