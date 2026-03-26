using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Modles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEasy.Data.Configurations
{
    internal class ProductTagConfigration : IEntityTypeConfiguration<ProductTag>
    {
        public void Configure(EntityTypeBuilder<ProductTag> builder)
        {
            builder.ToTable("ProductTags", "shop");

            builder.HasKey(pt => new { pt.ProductId, pt.TagId, });

            builder.HasOne(p => p.Products)
                .WithMany(pt => pt.ProductTags)
                .HasForeignKey(p=>p.ProductId);

            builder.HasOne(t=>t.Tags).WithMany(pt=>pt.ProductTags).HasForeignKey(t=>t.TagId);


        }
    }
}
