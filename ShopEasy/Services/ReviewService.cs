using ShopEasy.Data;
using ShopEasy.Modles;

namespace ShopEasy.Services
{
    internal class ReviewService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void PostReview(int customerId, int productId, int rating, string comment)
        {
            if (rating < 1 || rating > 5)
            {
                Console.WriteLine("Rating must be between 1 and 5.");
                return;
            }

            var review = new Review
            {
                CustomerId = customerId,
                ProductId = productId,
                Rating = rating,
                Comment = comment
            };

            _context.reviews.Add(review);
            _context.SaveChanges();
            Console.WriteLine("\n[Success] Review posted!");
        }

        public decimal ApplyDiscount(string code, decimal total)
        {
            var discount = _context.discounts
                .FirstOrDefault(d => d.Code == code && d.IsActive && d.ExpiresAt > DateTime.UtcNow);

            if (discount != null && discount.CurrentUses < discount.MaxUses)
            {
                decimal newTotal = total - (total * (discount.Percentage / 100));
                discount.CurrentUses++;
                _context.SaveChanges();

                Console.WriteLine($"[Discount Applied] {discount.Percentage}% OFF. New Total: {newTotal:C}");
                return newTotal;
            }

            Console.WriteLine("Discount code is invalid or expired.");
            return total;
        }
    }
}