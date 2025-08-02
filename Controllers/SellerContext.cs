using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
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

        public DbSet<cartsitems> CartsItems { get; set; }

        public DbSet<BillingInfo> BillingInfo { get; set; }

        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<ProductItem> ProductItems { get; set; }
        public DbSet<profiledetail> ProfileDetails { get; set; }
        public DbSet<Help> Help { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<profiledetail>().HasNoKey();
        }

    }
}
