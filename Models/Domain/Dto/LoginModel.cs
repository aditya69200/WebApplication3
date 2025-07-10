using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models.Domain.Dto
{
    public class LoginModel
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
