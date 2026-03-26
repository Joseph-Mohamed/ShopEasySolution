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
    internal class ProductConfigration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products", "shop");

            builder.HasKey(p => p.ProductId);

            builder.Property(pri => pri.Price)
                   .HasColumnType("decimal(18,2)");

            builder.Property(n => n.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.HasIndex(n => n.Name).IsUnique().HasDatabaseName("IX_Products_SKU");


            builder.HasOne(c => c.category)
                .WithMany(p => p.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(s => s.StockStatus);
               


            builder.Property(active => active.IsActive)
                   .HasDefaultValue(true);


        }
    }
}
