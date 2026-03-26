using ShopEasy.Data;
using ShopEasy.Modles;
using Microsoft.EntityFrameworkCore;

namespace ShopEasy.Services
{
    internal class PaymentService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void ProcessPayment(int orderId, string method)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var order = _context.orders
                    .Include(o => o.Payment)
                    .FirstOrDefault(o => o.OrderId == orderId);

                if (order == null)
                {
                    Console.WriteLine("\n[Error] Order not found!");
                    return;
                }

                if (order.Payment == null)
                {
                    order.Payment = new Payment
                    {
                        OrderId = orderId,
                        Amount = order.TotalAmount,
                        Status = "Completed",
                        Method = method,
                        PaidAt = DateTime.UtcNow
                    };
                }
                else
                {
                    order.Payment.Method = method;
                    order.Payment.Status = "Completed";
                    order.Payment.PaidAt = DateTime.UtcNow;
                }

                order.Status = "Paid";

                _context.SaveChanges();
                transaction.Commit();

                Console.WriteLine($"\n[Success] Payment of {order.TotalAmount:C} confirmed for Order #{orderId}.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine($"\n[Error] Payment failed: {ex.Message}");
            }
        }
    }
}