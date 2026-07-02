using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Repo;
using SmartStock.Infrastructure.Persistence.Data.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Infrastructure.Repo
{
    public class UnitOfWork(SmartStockDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<Type, object> _repos = new();
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var type = typeof(TEntity); 

            if (_repos.TryGetValue(type,out var repo))
            {
                return (IGenericRepository<TEntity, TKey>)repo;
            }

            var genericRepo = new GenericRepository<TEntity, TKey>(dbContext);
            _repos[type] = genericRepo;
            return genericRepo;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await dbContext.SaveChangesAsync();
        }


        private IDbContextTransaction? _currentTransaction;

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction is not null)
                throw new InvalidOperationException("A transaction is already in progress.");

            _currentTransaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction is null)
                throw new InvalidOperationException("No transaction is currently in progress.");

            try
            {
                await _currentTransaction.CommitAsync(cancellationToken);
            }
            finally
            {
                await DisposeCurrentTransactionAsync();
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction is null)
                return;

            try
            {
                await _currentTransaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                await DisposeCurrentTransactionAsync();
            }
        }

        private async Task DisposeCurrentTransactionAsync()
        {
            if (_currentTransaction is null)
                return;

            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }
}
