namespace ShopEasy.Modles
{
    public class Order
    {
        //**********
        public int OrderId { get; set; }

        // غير OrderDate لـ PlacedAt عشان تطابق الـ JSON
        public DateTime PlacedAt { get; set; }

        // أضف ShippedAt وخليها Nullable لأن مش كل الطلبات اتشحنت
        public DateTime? ShippedAt { get; set; }

        public decimal TotalAmount { get; set; }
        public string Status { get; set; }

        public int CustomerId { get; set; }
        public virtual Payment Payment { get; set; }
        public virtual Customer Customer { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
        
    }
}
