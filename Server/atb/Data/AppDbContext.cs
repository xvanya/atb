using atb.Models;
using Microsoft.EntityFrameworkCore;

namespace atb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product>? Products { get; set; }
        public DbSet<User>? Users { get; set; }
        public DbSet<Order>? Orders { get; set; }
        public DbSet<OrderItem>? OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //зробив 5 товарів на перевірку
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Apple", Price = 35.70m, Category="Fruits", ImageUrl = "apple.png" },
                new Product { Id = 2, Name = "Banana", Price = 25.60m, Category = "Fruits", ImageUrl = "banana.png" },
                new Product { Id = 3, Name = "Orange", Price = 30.50m, Category = "Fruits", ImageUrl = "orange.png" },
                new Product { Id = 4, Name = "Milk", Price = 20.99m, Category = "Dairy", ImageUrl = "milk.png" },
                new Product { Id = 5, Name = "Bread", Price = 22.22m, Category = "Bakery", ImageUrl = "bread.png" }
            );
        }
    }
}
