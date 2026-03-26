using Microsoft.EntityFrameworkCore;
using ShopEasy.Data;
using ShopEasy.Modles;

namespace ShopEasy.Services
{
    internal class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService()
        {
            _context = new AppDbContext();
        }

        public void ListActiveProducts()
        {
            var products = _context.Products
                .AsNoTracking()
                .Include(p => p.category)
                .Where(p => p.IsActive)
                .OrderBy(p => p.Price)
                .Select(p => new
                {
                    p.Name,
                    p.Price,
                    CategoryName = p.category.Name
                })
                .ToList();

            Console.WriteLine("\n--- Active Products ---");
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Name} | {p.Price:C} | Category: {p.CategoryName}");
            }
        }

        public void SearchProducts(string keyword)
        {
            var query = _context.Products
                .Where(p => p.Name.Contains(keyword) || p.category.Name.Contains(keyword))
                .ToList();

            if (!query.Any())
            {
                Console.WriteLine($"\nNo products found matching: {keyword}");
                return;
            }

            foreach (var r in query)
            {
                Console.WriteLine($"- {r.Name} ({r.Price:C})");
            }
        }

        public void ViewProductDetails(int productId)
        {
            var product = _context.Products
                .Include(p => p.ProductTags).ThenInclude(pt => pt.Tags)
                .Include(p => p.Reviews)
                .SingleOrDefault(p => p.ProductId == productId);

            if (product != null)
            {
                var avgRating = product.Reviews.Any() ? product.Reviews.Average(r => r.Rating) : 0;
                var reviewCount = product.Reviews.Count();

                Console.WriteLine($"\nProduct: {product.Name}");
                Console.WriteLine($"Rating: {avgRating:F1} ({reviewCount} reviews)");
                Console.WriteLine("Tags: " + string.Join(", ", product.ProductTags.Select(t => t.Tags.Name)));
            }
        }

        public void GetTopRatedProducts()
        {
            var topProducts = _context.Products
                .Where(p => p.Reviews.Any())
                .Select(p => new
                {
                    p.Name,
                    AverageRating = p.Reviews.Average(r => r.Rating)
                })
                .OrderByDescending(x => x.AverageRating)
                .Take(5)
                .ToList();

            Console.WriteLine("\n--- Top Rated Products ---");
            foreach (var p in topProducts)
                Console.WriteLine($"{p.Name}: {p.AverageRating:F1}");
        }

        public async Task DeactivateOutOfStockProductsAsync()
        {
            int updatedRows = await _context.Products
                .Where(p => p.StockQuantity == 0)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsActive, false));

            Console.WriteLine($"{updatedRows} products deactivated (Out of Stock).");
        }
    }
}