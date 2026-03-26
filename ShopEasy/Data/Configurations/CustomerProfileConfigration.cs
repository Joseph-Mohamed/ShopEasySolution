using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Modles;

namespace ShopEasy.Data.Configurations
{
    internal class CustomerProfileConfigration : IEntityTypeConfiguration<CustomerProfile>
    {
        public void Configure(EntityTypeBuilder<CustomerProfile> builder)
        {
            builder.ToTable("CustomerProfiles", "shop");
            builder.HasKey(x=>x.CustomerProfileId);
            builder.Property(cp => cp.Address).HasMaxLength(300);
            builder.Property(cp => cp.City).HasMaxLength(100);
            builder.Property(cp => cp.PostalCode).HasMaxLength(20);

            builder.Property(n => n.NationalId)
                .HasMaxLength(30)
                .HasColumnType("nchar(14)");

            builder.HasOne(cp=>cp.Customer)
                .WithOne(c => c.CustomerProfile)
                .HasForeignKey<CustomerProfile>(c=>c.CustomerId)
                // if i delete the customer from my application EFCore will go to the DB and delete it also automatic
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
