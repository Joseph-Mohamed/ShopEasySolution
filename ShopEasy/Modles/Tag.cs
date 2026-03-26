using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Modles
{
    public class Tag
    {
        public int TagId { get; set; }
        public string Name{ get; set; }

        public virtual ICollection<ProductTag> ProductTags { get; set; }
    }
}
