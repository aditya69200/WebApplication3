using Microsoft.EntityFrameworkCore;
using WebApplication3.Models.SellerModels;
using WebApplication3.Models.UserModel;

namespace WebApplication3.Controllers // Preferably move this to a separate folder like Data or Context
{
    public class SellerContext : DbContext
    {
        public SellerContext(DbContextOptions<SellerContext> options)
        : base(options)
        {

        }
        public DbSet<productmasterdata> ProductMasterData { get; set; }

        public DbSet<CartItem> CartItems { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CartItem>().HasKey(c => c.cartid);
        }

    }
}
