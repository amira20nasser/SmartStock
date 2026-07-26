using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SmartStock.Domain.Entities;
namespace SmartStock.Infrastructure.Persistence.Data.Configuration;

public sealed class WarehouseConfiguration : BaseConfiguration<Warehouse, Guid>
{
    public override void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        base.Configure(builder);

        builder.ToTable("Warehouses");
        builder.Property(warehouse => warehouse.Name).HasMaxLength(150).IsRequired();
        builder.Property(warehouse => warehouse.Location).HasMaxLength(250).IsRequired();
        builder.Property(warehouse => warehouse.ManagerId).IsRequired();
        builder.HasIndex(warehouse => warehouse.ManagerId).IsUnique();
        builder.HasOne(warehouse => warehouse.Manager)
            .WithOne()
            .HasForeignKey<Warehouse>(warehouse => warehouse.ManagerId)
            .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
    }
}
