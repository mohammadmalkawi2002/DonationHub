using DonationHub.Application.Common.Interfaces;
using DonationHub.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DonationHub.Infrastructure.Persistence.Repositories
{
    public class GenericRepository<TEntity>(AppDbContext dbContext) : IGenericRepository<TEntity>
        where TEntity : Entity
    {
        private readonly DbSet<TEntity> _dbSet = dbContext.Set<TEntity>();
        protected readonly AppDbContext _dbContext = dbContext;


        public async Task AddAsync(TEntity entity, CancellationToken ct = default)
        {
            await _dbSet.AddAsync(entity, ct);
        }

        public async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default, bool ignoreQueryFilters = false)
        {
            var query = _dbSet.AsQueryable();

            if (ignoreQueryFilters)
                query = query.IgnoreQueryFilters();

            return await query.AnyAsync(predicate, ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
           return await _dbSet.FirstOrDefaultAsync(x=>x.Id == id, ct);
        }

        public void Remove(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public void SetOriginalValue<TProperty>(TEntity entity, Expression<Func<TEntity, TProperty>> propertyExpression, TProperty value)
        {
            _dbSet.Entry(entity)
                .Property(propertyExpression)
                .OriginalValue = value;
        }
    }
}
