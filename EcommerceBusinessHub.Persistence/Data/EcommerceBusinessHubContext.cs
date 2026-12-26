using EcommerceBusinessHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EcommerceBusinessHub.Persistence.Data
{
    public class EcommerceBusinessHubContext:DbContext
    {
        public EcommerceBusinessHubContext(DbContextOptions<EcommerceBusinessHubContext> options):base(options)
        {
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }
        DbSet<Users> Users { get; set; }
        DbSet<Address> Addresses { get; set; }
        DbSet<Category> Category { get; set; }
        DbSet<Subcategory> Subcategory { get; set; }
        DbSet<AppFiles> AppFiles { get; set; }
        DbSet<Product> Products { get; set; }
        DbSet<ProductDetails> ProductDetails { get; set; }

        DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
    }
}
