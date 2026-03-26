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
    internal class TagConfigration : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            builder.ToTable("Tag", "shop");

            builder.Property(n => n.Name)
                   .IsRequired().HasMaxLength(50);

            builder.HasKey(t => t.TagId);
            builder.HasIndex(n=>n.Name).IsUnique().HasDatabaseName("IX_Tags_Name");

        }
    }
}
