using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models.SellerModels
{
    public class Help
    {
      
            [Key]
            [StringLength(200)]
            public string HelpId { get; set; }

            [Required]
            public string Message { get; set; }

            [Required]
            [StringLength(200)]
            public string UserId { get; set; }
       

    }
}
