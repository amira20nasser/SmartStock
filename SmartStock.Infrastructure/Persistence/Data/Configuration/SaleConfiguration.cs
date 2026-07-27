using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartStock.Domain.Entities;

namespace SmartStock.Infrastructure.Persistence.Data.Configuration;

public sealed class SaleConfiguration : BaseConfiguration<Sale, Guid>
{
    public override void Configure(EntityTypeBuilder<Sale> builder)
    {
        base.Configure(builder);

        builder.ToTable("Sales");
        builder.Property(sale => sale.TotalAmount).HasPrecision(18, 2);
        builder.HasOne(sale => sale.Customer)
            .WithMany()
            .HasForeignKey(sale => sale.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(sale => sale.Warehouse)
            .WithMany()
            .HasForeignKey(sale => sale.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
