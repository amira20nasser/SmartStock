using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartStock.Domain.Entities.Auth;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SmartStock.Infrastructure.Persistence.Data.Context
{
    public class SmartStockDbContext(DbContextOptions<SmartStockDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }
}
