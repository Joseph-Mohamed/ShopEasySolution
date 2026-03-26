using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Modles
{
    public class Review
    {
        public int ReviewId { get; set; }
        public int Rating { get; set; } // من 1 لـ 5
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }
    }
}
