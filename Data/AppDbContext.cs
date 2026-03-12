using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FastFoodApp.Models;

namespace FastFoodApp.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderDetail> OrderDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình kiểu decimal với độ chính xác 18,2
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            // === Seed danh mục ===
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Burgers" },
                new Category { Id = 2, Name = "Pizza" },
                new Category { Id = 3, Name = "Drinks" },
                new Category { Id = 4, Name = "Desserts" }
            );

            // === Seed sản phẩm ===
            modelBuilder.Entity<Product>().HasData(
                new Product
                    {
                        Id = 1,
                        Name = "Cheese Burger",
                        Description = "Beef patty with melted cheese, lettuce, and tomato",
                        Price = 6.49m,
                        ImageUrl = "/images/ham1.jpg",
                        IsFeatured = true,
                        CategoryId = 1
                    },
                    new Product
                    {
                        Id = 2,
                        Name = "Beef Burger",
                        Description = "Classic grilled beef burger with lettuce and pickles",
                        Price = 6.99m,
                        ImageUrl = "/images/ham2.jpg",
                        IsFeatured = false,
                        CategoryId = 1
                    },
                    new Product
                    {
                        Id = 3,
                        Name = "Chicken Burger",
                        Description = "Grilled chicken fillet with mayonnaise and lettuce",
                        Price = 6.29m,
                        ImageUrl = "/images/ham3.jpg",
                        IsFeatured = false,
                        CategoryId = 1
                    },

                    // Pizzas
                    new Product
                    {
                        Id = 4,
                        Name = "Cheese Pizza",
                        Description = "Mozzarella cheese with tomato sauce on crispy crust",
                        Price = 7.99m,
                        ImageUrl = "/images/pizza2.jpg",
                        IsFeatured = true,
                        CategoryId = 2
                    },
                    new Product
                    {
                        Id = 5,
                        Name = "Seafood Pizza",
                        Description = "Delicious pizza topped with shrimp, squid, and mozzarella",
                        Price = 9.49m,
                        ImageUrl = "/images/pizza3.jpg",
                        IsFeatured = false,
                        CategoryId = 2
                    },
                    new Product
                    {
                        Id = 6,
                        Name = "Classic Pizza",
                        Description = "Pepperoni, sausage, and veggies on tomato sauce base",
                        Price = 8.99m,
                        ImageUrl = "/images/pizza1.jpg",
                        IsFeatured = false,
                        CategoryId = 2
                    },

                    // Drinks
                    new Product
                    {
                        Id = 7,
                        Name = "Coca-Cola",
                        Description = "Chilled and refreshing Coca-Cola soft drink",
                        Price = 1.99m,
                        ImageUrl = "/images/coca.jpg",
                        IsFeatured = true,
                        CategoryId = 3
                    },
                    new Product
                    {
                        Id = 8,
                        Name = "Fanta",
                        Description = "Fruity orange-flavored soft drink",
                        Price = 1.99m,
                        ImageUrl = "/images/fanta.jpg",
                        IsFeatured = false,
                        CategoryId = 3
                    },
                    new Product
                    {
                        Id = 9,
                        Name = "Sprite",
                        Description = "Lemon-lime soda that is crisp and refreshing",
                        Price = 1.99m,
                        ImageUrl = "/images/sprite.jpg",
                        IsFeatured = false,
                        CategoryId = 3
                    },

                    // Desserts
                    new Product
                    {
                        Id = 10,
                        Name = "Chocolate Ice Cream",
                        Description = "Rich and creamy chocolate-flavored ice cream",
                        Price = 2.99m,
                        ImageUrl = "/images/socola.jpg",
                        IsFeatured = true,
                        CategoryId = 4
                    },
                    new Product
                    {
                        Id = 11,
                        Name = "Vanilla Ice Cream",
                        Description = "Smooth and sweet vanilla-flavored ice cream",
                        Price = 2.99m,
                        ImageUrl = "/images/vani.jpg",
                        IsFeatured = false,
                        CategoryId = 4
                    },
                    new Product
                    {
                        Id = 12,
                        Name = "Strawberry Ice Cream",
                        Description = "Sweet and fruity strawberry ice cream",
                        Price = 2.99m,
                        ImageUrl = "/images/dau.jpg",
                        IsFeatured = false,
                        CategoryId = 4
                    }
            );
        }
    }
}
