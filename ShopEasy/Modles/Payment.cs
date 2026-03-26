using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Modles
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; } 
        public DateTime? PaidAt { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } // Credit Card, PayPal, cash , vodafone cash
        public string Status { get; set; } // Pending, Completed, Failed

        public virtual Order Order { get; set; }
    }
}
