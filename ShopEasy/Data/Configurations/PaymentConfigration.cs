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
    internal class PaymentConfigration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments", "shop");
            builder.HasKey(p => p.PaymentId);

            builder.Property(p => p.Amount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(p => p.PaidAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(p => p.Method)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(p => p.Status)
                   .HasDefaultValue("Pending")
                   .HasMaxLength(20);

            builder.HasOne(p => p.Order)
                   .WithOne()
                   .HasForeignKey<Payment>(p => p.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
