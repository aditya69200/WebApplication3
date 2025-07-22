using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models.UserModel
{
    public class BillingInfo
    {
        [Key]
        [Required]
        public string infoid { get; set; }
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [EmailAddress]
        [Display(Name = "Email (Optional)")]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string Country { get; set; }

        [Required]
        public string State { get; set; }

        [Required]
        [Display(Name = "Zip Code")]
        public string Zip { get; set; }

        public string UserId { get; set; }
    }
}
