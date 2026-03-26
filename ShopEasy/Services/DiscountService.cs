using ShopEasy.Data;
using Microsoft.EntityFrameworkCore;

namespace ShopEasy.Services
{
    internal class DiscountService
    {
        private readonly AppDbContext _context;

        public DiscountService()
        {
            _context = new AppDbContext();
        }

        public decimal ApplyDiscount(string code, decimal currentTotal)
        {
            var discount = _context.discounts
                .SingleOrDefault(d => d.Code == code);

            if (discount == null || !discount.IsActive || discount.ExpiresAt < DateTime.UtcNow)
            {
                Console.WriteLine("Invalid or expired discount code.");
                return currentTotal;
            }

            if (discount.CurrentUses >= discount.MaxUses)
            {
                Console.WriteLine("Discount code usage limit reached.");
                return currentTotal;
            }

            decimal discountAmount = currentTotal * (discount.Percentage / 100);
            discount.CurrentUses++;

            _context.SaveChanges();

            return currentTotal - discountAmount;
        }

        public async Task BulkDeleteExpiredDiscountsAsync()
        {
            int deletedRows = await _context.discounts
                .Where(d => d.ExpiresAt < DateTime.UtcNow || !d.IsActive)
                .ExecuteDeleteAsync();

            Console.WriteLine($"Deleted {deletedRows} expired discounts.");
        }
    }
}