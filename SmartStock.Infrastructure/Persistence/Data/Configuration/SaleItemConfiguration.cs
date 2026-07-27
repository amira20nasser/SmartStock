using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartStock.Domain.Entities;

namespace SmartStock.Infrastructure.Persistence.Data.Configuration;

public sealed class SaleItemConfiguration : BaseConfiguration<SaleItem, Guid>
{
    public override void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        base.Configure(builder);

        builder.ToTable("SaleItems");
        builder.Property(item => item.SalePrice).HasPrecision(18, 2);
        builder.HasOne(item => item.Sale)
            .WithMany(sale => sale.Items)
            .HasForeignKey(item => item.SaleId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
