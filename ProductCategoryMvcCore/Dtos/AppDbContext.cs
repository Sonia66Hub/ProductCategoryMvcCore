using Microsoft.EntityFrameworkCore;
using ProductCategoryMvcCore.Models; // Ensure this namespace is correct

namespace ProductCategoryMvcCore.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategorys { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductCategory>().HasData(
                new ProductCategory { ProductCategoryId = 1, ProductCategoryName = "Laptop" },
                new ProductCategory { ProductCategoryId = 2, ProductCategoryName = "Books" },
                new ProductCategory { ProductCategoryId = 3, ProductCategoryName = "Mobile" }
            );     
            base.OnModelCreating(modelBuilder);
            // Ensure Email is unique
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
       
    }
}
