using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Infrastructure.Persistence.Data.Context
{
    public class SmartStockDbContext : IdentityDbContext<ApplicationUser>
    {
        public SmartStockDbContext(DbContextOptions<SmartStockDbContext> options) : base(options)
        {
        }

    }
}
