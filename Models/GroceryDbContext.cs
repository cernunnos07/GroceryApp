using Microsoft.EntityFrameworkCore;

namespace GroceryListEdrick.Models
{
    public class GroceryDbContext : DbContext
    {
        public GroceryDbContext() { }

        public GroceryDbContext(DbContextOptions<GroceryDbContext> options) : base(options) { }

        public DbSet<User> UsersT { get; set; }
        public DbSet<GroceryItem> GroceryItemT { get; set; }
        public DbSet<Category> CategoryT { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=GroceryDbEdrick;Trusted_Connection=True;",
                    options => options.EnableRetryOnFailure());  // Added retry logic
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Vegetables", CategoryDescription = "Fresh vegetables" },
                new Category { CategoryId = 2, CategoryName = "Fruits", CategoryDescription = "Fresh fruits" },
                new Category { CategoryId = 3, CategoryName = "Dairy", CategoryDescription = "Milk, cheese, eggs" },
                new Category { CategoryId = 4, CategoryName = "Beverages", CategoryDescription = "Drinks and juices" },
                new Category { CategoryId = 5, CategoryName = "Meat", CategoryDescription = "Fresh meat and poultry" },
                new Category { CategoryId = 6, CategoryName = "Bakery", CategoryDescription = "Bread and pastries" }
            );

            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    CategoryId = 1,
                    FirstName = "Admin",
                    LastName = "User",
                    Address = "123 Main St",
                    UserName = "admin",
                    Password = "admin123"
                },
                new User
                {
                    UserId = 2,
                    CategoryId = 1,
                    FirstName = "Edrick",
                    LastName = "Reyes",
                    Address = "456 Oak Ave",
                    UserName = "edrick",
                    Password = "edrick123"
                }
            );

            // Seed Grocery Items
            modelBuilder.Entity<GroceryItem>().HasData(
                new GroceryItem { ProductId = 1, CategoryId = 1, ProdName = "Carrots", Price = 2.99m },
                new GroceryItem { ProductId = 2, CategoryId = 1, ProdName = "Broccoli", Price = 3.49m },
                new GroceryItem { ProductId = 3, CategoryId = 2, ProdName = "Apples", Price = 4.99m },
                new GroceryItem { ProductId = 4, CategoryId = 2, ProdName = "Bananas", Price = 1.99m },
                new GroceryItem { ProductId = 5, CategoryId = 3, ProdName = "Milk", Price = 3.99m },
                new GroceryItem { ProductId = 6, CategoryId = 3, ProdName = "Cheese", Price = 5.49m },
                new GroceryItem { ProductId = 7, CategoryId = 4, ProdName = "Orange Juice", Price = 4.49m },
                new GroceryItem { ProductId = 8, CategoryId = 5, ProdName = "Chicken Breast", Price = 7.99m }
            );
        }
    }
}