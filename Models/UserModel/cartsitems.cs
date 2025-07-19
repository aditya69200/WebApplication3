using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models.UserModel
{
    public class cartsitems
    {
        internal string cartid;

        [Key]
        public string CartId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string UserId { get; set; }

        [Required]
        public string ProductId { get; set; }
    }
}
