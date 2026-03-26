using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShopEasy.Modles;
using System.Text.Json;

namespace ShopEasy.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductTag> productTags { get; set; }
        public DbSet<ProductImage> productImages { get; set; }
        public DbSet<Tag> tags { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerProfile> customerProfiles { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<OrderItem> orderItems { get; set; }
        public DbSet<Payment> payments { get; set; }
        public DbSet<Discount> discounts { get; set; }
        public DbSet<Review> reviews { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .Build();

                string connectionString = configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString);
                optionsBuilder.UseLazyLoadingProxies();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string jsonPath = Path.Combine(baseDir, "Data", "JsonData");

            var categories = JsonSerializer.Deserialize<List<Category>>(File.ReadAllText(Path.Combine(jsonPath, "categories.json")), options);
            if (categories != null) modelBuilder.Entity<Category>().HasData(categories);

            var customers = JsonSerializer.Deserialize<List<Customer>>(File.ReadAllText(Path.Combine(jsonPath, "customers.json")), options);
            if (customers != null) modelBuilder.Entity<Customer>().HasData(customers);

            var profiles = JsonSerializer.Deserialize<List<CustomerProfile>>(File.ReadAllText(Path.Combine(jsonPath, "customerProfiles.json")), options);
            if (profiles != null) modelBuilder.Entity<CustomerProfile>().HasData(profiles);

            var products = JsonSerializer.Deserialize<List<Product>>(File.ReadAllText(Path.Combine(jsonPath, "products.json")), options);
            if (products != null) modelBuilder.Entity<Product>().HasData(products);

            var tags = JsonSerializer.Deserialize<List<Tag>>(File.ReadAllText(Path.Combine(jsonPath, "tags.json")), options);
            if (tags != null) modelBuilder.Entity<Tag>().HasData(tags);

            var productTags = JsonSerializer.Deserialize<List<ProductTag>>(File.ReadAllText(Path.Combine(jsonPath, "productTags.json")), options);
            if (productTags != null) modelBuilder.Entity<ProductTag>().HasData(productTags);

            var discounts = JsonSerializer.Deserialize<List<Discount>>(File.ReadAllText(Path.Combine(jsonPath, "discounts.json")), options);
            if (discounts != null) modelBuilder.Entity<Discount>().HasData(discounts);

            var orders = JsonSerializer.Deserialize<List<Order>>(File.ReadAllText(Path.Combine(jsonPath, "orders.json")), options);
            if (orders != null) modelBuilder.Entity<Order>().HasData(orders);

            var orderItems = JsonSerializer.Deserialize<List<OrderItem>>(File.ReadAllText(Path.Combine(jsonPath, "orderItems.json")), options);
            if (orderItems != null) modelBuilder.Entity<OrderItem>().HasData(orderItems);

            var reviews = JsonSerializer.Deserialize<List<Review>>(File.ReadAllText(Path.Combine(jsonPath, "reviews.json")), options);
            if (reviews != null) modelBuilder.Entity<Review>().HasData(reviews);

            var payments = JsonSerializer.Deserialize<List<Payment>>(File.ReadAllText(Path.Combine(jsonPath, "payments.json")), options);
            if (payments != null) modelBuilder.Entity<Payment>().HasData(payments);
        }
    }
}