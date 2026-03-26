using ShopEasy.Data;
using ShopEasy.Modles;
using Microsoft.EntityFrameworkCore;

namespace ShopEasy.Services
{
    internal class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService()
        {
            _context = new AppDbContext();
        }

        public void PlaceOrder(int customerId, List<(int productId, int quantity)> items)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var order = new Order
                {
                    CustomerId = customerId,
                    PlacedAt = DateTime.UtcNow,
                    Status = "Pending",
                    OrderItems = new List<OrderItem>()
                };

                decimal totalAmount = 0;

                foreach (var item in items)
                {
                    var product = _context.Products.Find(item.productId);
                    if (product == null || product.StockQuantity < item.quantity)
                        throw new Exception($"Product {item.productId} is out of stock!");

                    product.StockQuantity -= item.quantity;

                    var orderItem = new OrderItem
                    {
                        ProductId = item.productId,
                        Quantity = item.quantity,
                        UnitPrice = product.Price
                    };

                    totalAmount += (orderItem.UnitPrice * orderItem.Quantity);
                    order.OrderItems.Add(orderItem);
                }

                order.TotalAmount = totalAmount;
                _context.orders.Add(order);
                _context.SaveChanges();

                var payment = new Payment
                {
                    OrderId = order.OrderId,
                    Amount = totalAmount,
                    Status = "Pending",
                    Method = "Cash"
                };

                _context.payments.Add(payment);
                _context.SaveChanges();

                transaction.Commit();
                Console.WriteLine("Order placed and items reserved successfully!");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public void ViewOrderHistory(int customerId)
        {
            var orders = _context.orders
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.OrderItems)
                .Include(o => o.Payment)
                .OrderByDescending(o => o.PlacedAt)
                .ToList();

            foreach (var o in orders)
            {
                Console.WriteLine($"Order #{o.OrderId} | Date: {o.PlacedAt} | Status: {o.Status} | Total: {o.TotalAmount:C}");
            }
        }

        public void CancelOrder(int orderId)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var order = _context.orders
                    .Include(o => o.OrderItems)
                    .Include(o => o.Payment)
                    .SingleOrDefault(o => o.OrderId == orderId && o.Status == "Pending");

                if (order == null) throw new Exception("Order not found or cannot be cancelled.");

                order.Status = "Cancelled";

                foreach (var item in order.OrderItems)
                {
                    var product = _context.Products.Find(item.ProductId);
                    if (product != null) product.StockQuantity += item.Quantity;
                }

                if (order.Payment != null) order.Payment.Status = "Refunded";

                _context.SaveChanges();
                transaction.Commit();
                Console.WriteLine("Order cancelled and stock restored.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public void GetMonthlyRevenueReport()
        {
            var report = _context.orders
                .Where(o => o.Status == "Delivered")
                .GroupBy(o => o.PlacedAt.Month)
                .Select(g => new {
                    Month = g.Key,
                    Revenue = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(g => g.Month)
                .ToList();

            foreach (var r in report) Console.WriteLine($"Month: {r.Month} | Revenue: {r.Revenue:C}");
        }

        public void GetPendingOrdersRaw()
        {
            // تأكد إن اسم الجدول في الداتابيز هو Orders فعلاً
            var pending = _context.orders
                .FromSqlRaw("SELECT * FROM Orders WHERE Status = 'Pending'")
                .ToList();

            foreach (var o in pending) Console.WriteLine($"Pending Order: {o.OrderId}");
        }
    }
}