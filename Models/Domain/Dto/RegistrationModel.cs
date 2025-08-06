using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models.Domain.Dto
{
    public class RegistrationModel
    {
        [Required]
        public string Username { get; set; }
        [Required]
        public string name { get; set; }
        [Required]
        [EmailAddress]
        public string email { get; set; }
        [Required]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
    ErrorMessage = "Password must be at least 8 characters long, contain uppercase, lowercase, a number and a special character.")]
        public string password { get; set; }
        [Required]
        [Compare("password")]
        public string confirmpassword { get; set; }
        [Required]
        public string phone { get; set; }
        [Required]
        public string ?role { get; set; }

        public string? Otp { get; set; }

    }
}
