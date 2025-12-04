using Onboarding.Domain.Entities;

namespace Onboarding.Application.Interfaces
{
    // Inherits common methods from IRepository<UserAccount>
    public interface IUserAccountRepository : IRepository<UserAccount>
    {
        Task<UserAccount?> GetByExternalIdAsync(string externalId);
    }
}