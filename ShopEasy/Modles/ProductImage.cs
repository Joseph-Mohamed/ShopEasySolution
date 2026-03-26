using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Modles
{
    public class ProductImage
    {
        public int ProductImageId { get; set; }
        public string ImageUrl { get; set; }
        public bool IsMain { get; set; } 

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }
    }
}
