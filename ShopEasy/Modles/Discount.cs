using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Modles
{
    public class Discount
    {
        public int DiscountId { get; set; }
        public string Code { get; set; }
        public decimal Percentage { get; set; }
        public bool IsActive { get; set; }
        public DateTime ExpiresAt { get; set; }
        public int MaxUses { get; set; }
        public int CurrentUses { get; set; }
    }
}
