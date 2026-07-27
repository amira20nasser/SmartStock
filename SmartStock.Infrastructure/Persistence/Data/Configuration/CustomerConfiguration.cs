using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartStock.Domain.Entities;

namespace SmartStock.Infrastructure.Persistence.Data.Configuration;

public sealed class CustomerConfiguration : BaseConfiguration<Customer, Guid>
{
    public override void Configure(EntityTypeBuilder<Customer> builder)
    {
        base.Configure(builder);

        builder.ToTable("Customers");
        builder.Property(customer => customer.Name).HasMaxLength(150).IsRequired();
        builder.Property(customer => customer.Phone).HasMaxLength(30);
        builder.Property(customer => customer.Email).HasMaxLength(100);
    }
}
