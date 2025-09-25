using CandleShop.Catalog.Domain.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CandleShop.Catalog.Infrastructure.Products
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedNever();
            builder.Property(m => m.Name).IsRequired().IsUnicode().HasMaxLength(50);
            builder.Property(m => m.Description).IsRequired(false).HasMaxLength(200);
        }
    }
}
