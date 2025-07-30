using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace WebApplication3.Models.UserModel
{
    public class ProductItem
    {
        [Key]
        public int Id { get; set; }  // Primary key

        public string ProductId { get; set; }
        public int Count { get; set; }

        [ForeignKey("OrderId")]
        public string OrderId { get; set; }  // Foreign key
        [AllowNull]
        public string shippingstatus { get; set; }
        public OrderDetail Order { get; set; }

    }
}
