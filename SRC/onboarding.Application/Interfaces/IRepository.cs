using Onboarding.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    // T must be an entity that inherits from BaseEntity
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        // We can add other common methods here (e.g., GetAllAsync)
    }
}