using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Modles;

namespace ShopEasy.Data.Configurations
{
    internal class ReviewConfigration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews", "shop");
            builder.HasKey(r => r.ReviewId);

            builder.Property(r => r.Rating)
                   .IsRequired();

            builder.Property(r => r.Comment)
                   .HasMaxLength(1000);

            builder.Property(r => r.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            // ana hna brbot el rate with customer
            builder.HasOne(r => r.Customer)
                   .WithMany() // el customer 3ml rates l7agat kteer
                   .HasForeignKey(r => r.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // ana hna brbt el fate with product
            builder.HasOne(r => r.Product)
                   .WithMany() // el product leh rates kteer
                   .HasForeignKey(r => r.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

          
        }
    }
}




