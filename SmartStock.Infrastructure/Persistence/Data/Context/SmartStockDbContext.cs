using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartStock.Domain.Entities;

namespace SmartStock.Infrastructure.Persistence.Data.Context;

public class SmartStockDbContext : IdentityDbContext<ApplicationUser>
{
    public SmartStockDbContext(DbContextOptions<SmartStockDbContext> options) : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(SmartStockDbContext).Assembly);
    }
}
