using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Infrastructure.Data;

namespace Onboarding.Infrastructure.Repositories
{
    public class ParentRepository : BaseRepository<ParentGuardian>, IParentRepository
    {
        public ParentRepository(OnboardingDbContext context) : base(context)
        {
            // The BaseRepository already handles most of the CRUD operations
        }
    }
}