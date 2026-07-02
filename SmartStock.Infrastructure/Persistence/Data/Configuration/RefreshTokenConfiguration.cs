using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartStock.Domain.Entities.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Infrastructure.Persistence.Data.Configuration
{
    public sealed class RefreshTokenConfiguration : BaseConfiguration<RefreshToken, Guid>
    {
        public override void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.TokenHash)
                .IsRequired()
                .HasMaxLength(64);

            builder.Property(x => x.UserId)
                .IsRequired();

            builder.Property(x => x.ExpiresAtUtc)
                .IsRequired();

            builder.HasIndex(x => x.TokenHash)
                .IsUnique();

            builder.HasIndex(x => x.UserId);

            // Configure relationships if needed
            // builder.HasOne(...)
        }
    }
}
