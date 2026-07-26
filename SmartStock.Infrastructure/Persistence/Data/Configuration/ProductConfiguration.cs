using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartStock.Domain.Entities;

namespace SmartStock.Infrastructure.Persistence.Data.Configuration;

public sealed class ProductConfiguration : BaseConfiguration<Product, Guid>
{
    public override void Configure(EntityTypeBuilder<Product> builder)
    {
        base.Configure(builder);

        builder.ToTable("Products");
        builder.Property(product => product.Name).HasMaxLength(150).IsRequired();
        builder.Property(product => product.Sku).HasMaxLength(64).IsRequired();
        builder.HasIndex(product => product.Sku).IsUnique();
        builder.Property(product => product.Category).HasMaxLength(100);
        builder.Property(product => product.UnitPrice).HasPrecision(18, 2);
        builder.Property(product => product.CostPrice).HasPrecision(18, 2);
        builder.Property(product => product.UnitOfMeasure).HasMaxLength(30).IsRequired();
    }
}
