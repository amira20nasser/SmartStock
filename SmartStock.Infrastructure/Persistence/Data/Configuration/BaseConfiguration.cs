using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Infrastructure.Persistence.Data.Configuration
{
    public class BaseConfiguration<TEntity, TKey> : IEntityTypeConfiguration<TEntity> where TEntity : BaseEntity<TKey>
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CreatedAtUtc)
             .HasDefaultValueSql("GETUTCDATE()")
             .ValueGeneratedOnAdd()
             .IsRequired();
        }
    }
}