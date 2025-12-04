using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    // Contract for provisioning user accounts (handles authentication/authorization concerns)
    public interface IIdentityService
    {
        // Creates the user account in the central identity store
        Task<string> CreateParentAccountAsync(string email, string password, string firstName, string lastName);
    }
}