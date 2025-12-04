using Onboarding.Domain.Enums;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    // Contract for interacting with the external Identity/Authentication provider
    public interface IAuthService
    {
        /// <summary>
        /// Validates user credentials externally and returns a signed JWT token string.
        /// </summary>
        /// <param name="email">User's login email.</param>
        /// <param name="password">User's password.</param>
        /// <returns>The JWT token string.</returns>
        Task<string> LoginAsync(string email, string password);

        /// <summary>
        /// Retrieves core local user info after external validation.
        /// </summary>
        Task<(Guid LocalId, UserRole Role)> GetLocalUserByExternalIdAsync(string externalId);
    }
}