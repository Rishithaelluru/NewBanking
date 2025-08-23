using CBLOSproject.Models;
using System.ComponentModel.DataAnnotations;

using System.Text.Json.Serialization;

namespace CorporateBankLoan.Models

{

    public class UserProfile

    {

        [Key]

        public int UserId { get; set; }

        [Required, StringLength(50)]

        public string Username { get; set; }

        [Required, StringLength(255)]

        public string Password { get; set; }

        [Required]

        [EnumDataType(typeof(UserRole))]

        [JsonConverter(typeof(JsonStringEnumConverter))]

        public UserRole Role { get; set; }

        [StringLength(100)]

        [EmailAddress]

        public string Email { get; set; }

        public string IdentityUserId { get; set; }

        public ApplicationUser IdentityUser { get; set; }

    }

    public enum UserRole

    {

        USER,

        ADMIN

    }

}


