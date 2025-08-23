using System.ComponentModel.DataAnnotations;

namespace CBLOSproject.DTO
{
    public class RegisterUserDto
    {
        [Required]
        public string Username { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Required, DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Role { get; set; }

        public string? FullName { get; set; }
    }
}
