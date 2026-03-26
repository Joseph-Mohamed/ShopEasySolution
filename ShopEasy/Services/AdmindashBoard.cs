using ShopEasy.Data;
using Microsoft.EntityFrameworkCore;
using ShopEasy.Modles;

namespace ShopEasy.Services
{
    internal class AdminDashboard
    {
        private readonly AppDbContext _context;

        public AdminDashboard()
        {
            _context = new AppDbContext();
        }

        public void GetProductReviews(int productId)
        {
            var product = _context.Products
                .Include(p => p.Reviews)
                .FirstOrDefault(p => p.ProductId == productId);

            if (product != null)
            {
                Console.WriteLine($"\nProduct: {product.Name}");
                foreach (var review in product.Reviews)
                {
                    Console.WriteLine($"Review: {review.Comment}");
                }
            }
        }

        public void GetCustomerDataSplit(int customerId)
        {
            var customer = _context.Customers
                .AsSplitQuery()
                .Include(c => c.Orders)
                    .ThenInclude(o => o.OrderItems)
                .Include(c => c.Reviews)
                .FirstOrDefault(c => c.CustomerId == customerId);

            if (customer != null)
            {
                Console.WriteLine($"\nCustomer: {customer.FullName}");
                Console.WriteLine("Orders:");
                foreach (var order in customer.Orders)
                {
                    Console.WriteLine($"Order ID: {order.OrderId}");
                }
            }
        }

        public void FindCustomersWithNoOrders()
        {
            var customers = _context.Customers
                .Where(c => !c.Orders.Any())
                .Select(c => new { c.FullName, c.Email })
                .ToList();

            Console.WriteLine("\nCustomers with no orders:");
            foreach (var c in customers)
            {
                Console.WriteLine($"{c.FullName} - {c.Email}");
            }
        }

        public void GetProductsRankedBySales()
        {
            var sales = _context.Products
                .Join(_context.orderItems,
                      p => p.ProductId,
                      oi => oi.ProductId,
                      (p, oi) => new { p.Name, oi.Quantity })
                .GroupBy(x => x.Name)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalSold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .ToList();

            Console.WriteLine("\nTop Selling Products:");
            foreach (var s in sales)
            {
                Console.WriteLine($"{s.ProductName}: {s.TotalSold}");
            }
        }
    }
}