using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Modles;

namespace ShopEasy.Data.Configurations
{
    internal class CustomerConfigration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers", "shop");
            builder.HasKey(x => x.CustomerId);
            builder.Property(x => x.CustomerId).HasColumnName("Customer_Id");

            builder.Property(x => x.FullName)
                   .IsRequired()
                   .HasMaxLength(150)
                   .HasColumnName("full_name")
                   .HasComment("Customer full legal name");

            builder.Property(e => e.Email)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.HasIndex(e => e.Email).IsUnique().HasDatabaseName("IX_Customers_Email");


            builder.Property(p => p.PhoneNumber)
                   .IsRequired(false)
                   .HasMaxLength(20);

            builder.Property(c => c.CreatedAt).HasDefaultValueSql("GETUTCDATE()");


        }
    }
}
