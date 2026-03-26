using ShopEasy.Modles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Modles
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }

        // One-to-One
        public virtual CustomerProfile CustomerProfile { get; set; }

        // One-to-Many
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        // One-to-Many
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();


    }
}
