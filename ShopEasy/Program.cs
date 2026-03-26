using ShopEasy.Services;

namespace ShopEasy
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // تعريف الـ Services
            var customerService = new CustomerService();
            var productService = new ProductService();
            var orderService = new OrderService();
            var discountService = new DiscountService();
            var adminBoard = new AdminDashboard();

            Console.WriteLine("--- 1. Customer Management ---");
            customerService.RegisterCustomer("Youssef Ahmed", "youssef_new@example.com", "0123456789", "123 Cairo St", "Cairo", "299010177");
            customerService.UpdateCustomerAddress(1, "Modified Cairo St, Egypt");

            Console.WriteLine("\n--- 2. Product Catalog ---");
            productService.ListActiveProducts();
            productService.GetTopRatedProducts();
            await productService.DeactivateOutOfStockProductsAsync();

            Console.WriteLine("\n--- 3. Order Processing & Transactions ---");
            var itemsToOrder = new List<(int productId, int quantity)> { (1, 1), (2, 1) };
            try
            {
                orderService.PlaceOrder(1, itemsToOrder);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Order Error: {ex.Message}");
            }

            Console.WriteLine("\n--- 4. Discounts & Payments ---");
            decimal totalBefore = 5000;
            decimal totalAfter = discountService.ApplyDiscount("SAVE10", totalBefore);

            Console.WriteLine("\n--- 5. Advanced Queries & Admin Reports ---");
            orderService.GetMonthlyRevenueReport();
            adminBoard.FindCustomersWithNoOrders();
            adminBoard.GetProductsRankedBySales();

            Console.WriteLine("\n--- 6. Cleanup ---");
            await discountService.BulkDeleteExpiredDiscountsAsync();

            Console.ReadLine(); 
        }
    }
}