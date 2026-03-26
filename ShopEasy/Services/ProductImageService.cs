using ShopEasy.Data;
using Microsoft.EntityFrameworkCore;

namespace ShopEasy.Services
{
    internal class ProductImageService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void DisplayProductImages(int productId)
        {
            var images = _context.productImages
                .Where(i => i.ProductId == productId)
                .ToList();

            Console.WriteLine($"\n--- Images for Product ID: {productId} ---");
            foreach (var img in images)
            {
                Console.WriteLine($"- URL: {img.ImageUrl} {(img.IsMain ? "Main" : "")}");
            }
        }

        public void DisplayProductTags(int productId)
        {
            var tags = _context.productTags
                .Include(pt => pt.Tags)
                .Where(pt => pt.ProductId == productId)
                .Select(pt => pt.Tags.Name)
                .ToList();

            if (tags.Any())
            {
                Console.WriteLine($"\nTags: {string.Join(", ", tags)}");
            }
            else
            {
                Console.WriteLine("\nNo tags found for this product.");
            }
        }
    }
}