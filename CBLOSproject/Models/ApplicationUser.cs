using Microsoft.AspNetCore.Identity;

namespace CBLOSproject.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Department { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
}
