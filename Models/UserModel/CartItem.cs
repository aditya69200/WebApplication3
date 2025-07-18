using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models.UserModel
{
    public class CartItem
    {
        [Required]
        [Key]
       public  string cartid;

        string productid;
         
        string userid; 
    }
}
