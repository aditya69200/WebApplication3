using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models.UserModel
{
    public class ProductItem
    {
        [Key]
        public int Id { get; set; }  // Primary key

        public string ProductId { get; set; }
        public int Count { get; set; }

        public string OrderId { get; set; }  // Foreign key
        public OrderDetail Order { get; set; }
    }
}
