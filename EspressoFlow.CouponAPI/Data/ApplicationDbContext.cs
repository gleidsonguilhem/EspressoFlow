using EspressoFlow.CouponAPI.Models;
using Microsoft.EntityFrameworkCore;


namespace EspressoFlow.CouponAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Coupon>().HasData(
                new Coupon { CouponId = 1, CouponCode = "Get 10% off on Latte", MinAmount = 10 },
                new Coupon { CouponId = 2, CouponCode = "Get 15% off on Cappuccino", MinAmount = 15 },
                new Coupon { CouponId = 3, CouponCode = "Get 20% off on Espresso", MinAmount = 20 }
            );
        }



    }
}
