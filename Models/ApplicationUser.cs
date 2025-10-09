using Microsoft.AspNetCore.Identity;

namespace projectAsp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
