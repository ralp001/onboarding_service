using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Infrastructure.Data;

namespace Onboarding.Infrastructure.Repositories
{
    public class UserAccountRepository : BaseRepository<UserAccount>, IUserAccountRepository
    {
        public UserAccountRepository(OnboardingDbContext context) : base(context)
        {
        }
        public async Task<UserAccount?> GetByExternalIdAsync(string externalId)
        {
            // Use _dbSet (DbSet<UserAccount>) inherited from BaseRepository
            return await _dbSet
                .FirstOrDefaultAsync(u => u.ExternalId == externalId);
        }
    }
}