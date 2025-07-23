using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models.UserModel
{
    public class OrderDetail
    {
        [Key]
        [Required]
        public string OrderId { get; set; }

        public List<ProductItem> Products { get; set; }

        public string UserId { get; set; }

        public string PaymentStatus { get; set; }
    }

}
