using System.ComponentModel.DataAnnotations;

namespace CBLOSproject.Models.DTO
{
    public class LoginModelDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
