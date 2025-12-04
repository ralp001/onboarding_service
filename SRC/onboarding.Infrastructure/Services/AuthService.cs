using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Onboarding.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserAccountRepository _userAccountRepository;
        private readonly IConfiguration _configuration;
        // In a real system, you'd inject an HTTP client to talk to the external auth server.

        public AuthService(IUserAccountRepository userAccountRepository, IConfiguration configuration)
        {
            _userAccountRepository = userAccountRepository;
            _configuration = configuration;
        }

        public async Task<string> LoginAsync(string email, string password)
        {
            // --- 1. SIMULATION: Validate against a local or external store ---

            // In a real system: HTTP POST to external Identity Server with (email, password).
            // Identity Server hashes the password, validates, and returns the ExternalId.

            // For simplicity, we fetch the local user account by email (This is NOT how a real system works!)
            // A real system would have a dedicated repository method to get a user by email/password hash.
            // We use GetLocalUserByExternalIdAsync below as a placeholder for fetching user details.

            // Assume external validation succeeded and provided an ExternalId:
            string simulatedExternalId = $"ID-ACCT-{email.GetHashCode().ToString()[..8]}";

            // --- 2. Retrieve Local Profile (Required for Application Access) ---
            var (localId, role) = await GetLocalUserByExternalIdAsync(simulatedExternalId);

            if (localId == Guid.Empty) return string.Empty; // User not found locally

            // --- 3. Generate JWT Token ---
            var tokenHandler = new JwtSecurityTokenHandler();

            // NOTE: The secret key should be stored securely in configuration/secrets manager.
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:SecretKey"] ?? "VERY_LONG_AND_SECURE_SECRET_KEY");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, localId.ToString()),
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Role, role.ToString())
                    // Add custom claims like "ParentId", "StaffId", or "ApplicationId" here
                }),
                Expires = DateTime.UtcNow.AddHours(2), // Token valid for 2 hours
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<(Guid LocalId, UserRole Role)> GetLocalUserByExternalIdAsync(string externalId)
        {
            // In a real scenario, this would look up the UserAccount based on the ID returned by the external service.
            var user = await _userAccountRepository.GetByExternalIdAsync(externalId);

            if (user == null) return (Guid.Empty, UserRole.Parent);

            return (user.Id, user.Role);
        }
    }
}