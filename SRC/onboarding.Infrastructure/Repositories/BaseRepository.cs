using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.Infrastructure.Repositories
{
    // Implementation of the generic IRepository interface
    public abstract class BaseRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly OnboardingDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(OnboardingDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(Guid id)
        {
            // Use FindAsync for primary key lookup (efficient)
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task UpdateAsync(T entity)
        {
            // Attach the entity to the context and mark its state as modified.
            // Note: SaveChangesAsync in DbContext handles audit fields (Created/Modified dates)
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        // You would typically add GetAllAsync, GetWhereAsync, etc., here as well.
    }
}