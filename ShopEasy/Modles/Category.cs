using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Modles
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name{ get; set; }
        public string Slug{ get; set; }

        public int? ParentCategoryId { get; set; }

        public virtual Category ParentCategory{ get; set; }
        public virtual ICollection<Category> SubCategory { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
