using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Modles
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public string SKU { get; set; }

        public string StockStatus => StockQuantity > 0 ? "In Stock" : "Out of Stock";

        public int CategoryId { get; set; }

        public virtual  Category category { get; set; }
                
        public virtual ICollection<ProductTag> ProductTags { get; set; }
        public virtual ICollection<ProductImage> ProductImages { get; set; }
        public virtual ICollection<OrderItem>  orderItems { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
    }
}
