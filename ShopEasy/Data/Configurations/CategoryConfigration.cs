using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Modles;

namespace ShopEasy.Data.Configurations
{
    internal class CategoryConfigration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories", "shop");
            builder.Property(n => n.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(s => s.Slug)
                   .IsRequired()
                   .HasMaxLength(120);

            builder.HasIndex(s => s.Slug).IsUnique().HasDatabaseName("IX_Categories_Slug");
            builder.HasKey(c => c.CategoryId);

            builder.HasOne(p=>p.ParentCategory)
                .WithMany(sub=>sub.SubCategory)
                .HasForeignKey(p => p.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
