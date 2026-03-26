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
    internal class DiscountConfigration : IEntityTypeConfiguration<Discount>
    {
        public void Configure(EntityTypeBuilder<Discount> builder)
        {
            builder.ToTable("Discounts", "shop");
            builder.HasKey(d => d.DiscountId);

            builder.Property(d => d.Code)
                   .IsRequired()
                   .HasMaxLength(50);

            // lazm code el discount ekon unique
            builder.HasIndex(d => d.Code)
                   .IsUnique()
                   .HasDatabaseName("IX_Discounts_Code");

            builder.Property(d => d.Percentage)
                   .HasColumnType("decimal(5,2)")
                   .IsRequired();

            builder.Property(d => d.IsActive)
                   .HasDefaultValue(true);
        }
    }
}
