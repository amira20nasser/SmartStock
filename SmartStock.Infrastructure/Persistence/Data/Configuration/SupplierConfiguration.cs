using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartStock.Domain.Entities;

namespace SmartStock.Infrastructure.Persistence.Data.Configuration;

public sealed class SupplierConfiguration : BaseConfiguration<Supplier, Guid>
{
    public override void Configure(EntityTypeBuilder<Supplier> builder)
    {
        base.Configure(builder);

        builder.ToTable("Suppliers");
        builder.Property(supplier => supplier.Name).HasMaxLength(150).IsRequired();
        builder.Property(supplier => supplier.Phone).HasMaxLength(30);
        builder.Property(supplier => supplier.Email).HasMaxLength(100);
    }
}
