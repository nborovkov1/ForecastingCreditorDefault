using Microsoft.AspNetCore.Identity;

namespace ForecastingCreditorDefaultBackend.Models
{
    public class User: IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
