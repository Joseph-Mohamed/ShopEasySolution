using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Modles
{
    public class ProductTag
    {
        public virtual Product Products { get; set; }
        public virtual Tag Tags { get; set; }
        public int ProductId { get; set; }
        public int TagId { get; set; }
    }
}
