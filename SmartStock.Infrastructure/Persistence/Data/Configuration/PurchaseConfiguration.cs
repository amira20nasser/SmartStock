using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartStock.Domain.Entities;

namespace SmartStock.Infrastructure.Persistence.Data.Configuration;

public sealed class PurchaseConfiguration : BaseConfiguration<Purchase, Guid>
{
    public override void Configure(EntityTypeBuilder<Purchase> builder)
    {
        base.Configure(builder);

        builder.ToTable("Purchases");
        builder.Property(purchase => purchase.TotalCost).HasPrecision(18, 2);
        builder.HasOne(purchase => purchase.Supplier)
            .WithMany()
            .HasForeignKey(purchase => purchase.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(purchase => purchase.Warehouse)
            .WithMany()
            .HasForeignKey(purchase => purchase.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
