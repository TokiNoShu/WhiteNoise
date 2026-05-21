using Microsoft.EntityFrameworkCore;
using System.IO;

namespace WhiteNoise.Model
{
    public class ModelContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductSpecification> ProductSpecifications { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<Warranty> Warranties { get; set; }
        public DbSet<ProductSerialNumber> ProductSerialNumbers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string projectDir = GetProjectDirectory();
                string dbPath = Path.Combine(projectDir, "music_shop.db");
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }
        private string GetProjectDirectory()
        {
            var directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (directory != null && !directory.GetFiles("*.csproj").Any())
            {
                directory = directory.Parent;
            }
            if (directory == null)
                throw new System.Exception("Не удалось найти корень проекта (файл .csproj).");
            return directory.FullName;
        }
    }
}
