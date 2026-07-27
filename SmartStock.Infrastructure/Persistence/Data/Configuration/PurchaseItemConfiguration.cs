using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartStock.Domain.Entities;

namespace SmartStock.Infrastructure.Persistence.Data.Configuration;

public sealed class PurchaseItemConfiguration : BaseConfiguration<PurchaseItem, Guid>
{
    public override void Configure(EntityTypeBuilder<PurchaseItem> builder)
    {
        base.Configure(builder);

        builder.ToTable("PurchaseItems");
        builder.Property(item => item.CostPrice).HasPrecision(18, 2);
        builder.HasOne(item => item.Purchase)
            .WithMany(purchase => purchase.Items)
            .HasForeignKey(item => item.PurchaseId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
