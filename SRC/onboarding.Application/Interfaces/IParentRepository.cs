using Onboarding.Domain.Entities;

namespace Onboarding.Application.Interfaces
{
    // Inherits common methods from IRepository<ParentGuardian>
    public interface IParentRepository : IRepository<ParentGuardian>
    {
        // No specialized methods currently required, but the interface still exists 
        // to enforce boundary separation and dependency injection registration.
    }
}