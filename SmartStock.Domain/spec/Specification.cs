using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SmartStock.Domain.spec
{
    public abstract class Specification<TEntity> : ISpecification<TEntity>
    {
        public Expression<Func<TEntity, bool>>? Criteria { get; protected set; }

        public List<Expression<Func<TEntity, object>>> Includes { get; } = [];

        protected void AddInclude(Expression<Func<TEntity, object>> include)
        {
            Includes.Add(include);
        }
    }
}
