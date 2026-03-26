using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Modles;

namespace ShopEasy.Data.Configurations
{
    internal class OrderItemConfigration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems", "shop"); // Rule 1
            builder.HasKey(oi => oi.OrderItemId);

            builder.Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)"); 
            builder.Property(oi => oi.Quantity).IsRequired();

            // Rule 3: Composite Index
            builder.HasIndex(oi => new { oi.OrderId, oi.ProductId })
                   .HasDatabaseName("IX_OrderItems_Order_Product");

            // Rule 4 & 5: Relationships
            builder.HasOne(oi => oi.Order)
                   .WithMany(o => o.OrderItems)
                   .HasForeignKey(oi => oi.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(oi => oi.Product)
                   .WithMany(p => p.orderItems)
                   .HasForeignKey(oi => oi.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
