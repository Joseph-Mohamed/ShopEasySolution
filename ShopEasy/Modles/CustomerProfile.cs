using ShopEasy.Modles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Modles
{
    public class CustomerProfile
    {

        public int CustomerProfileId { get; set; }
        public int CustomerId { get; set; } // FK
        public string NationalId { get; set; }
        public string Address { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }

        // Navigation Prop
        public virtual Customer Customer { get; set; }

    }
}
