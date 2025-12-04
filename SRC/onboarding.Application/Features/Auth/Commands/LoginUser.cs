using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;

namespace Onboarding.Application.Features.Auth.Commands
{
    // Response DTO can be a simple class or record if more data is needed
    public record LoginResponse(string Token, string Message);

    public class LoginUserCommand : IRequest<LoginResponse>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginResponse>
    {
        private readonly IAuthService _authService;

        // We use the UserAccountRepository to find the local profile after external auth
        private readonly IUserAccountRepository _userAccountRepository;

        public LoginUserCommandHandler(IAuthService authService, IUserAccountRepository userAccountRepository)
        {
            _authService = authService;
            _userAccountRepository = userAccountRepository;
        }

        public async Task<LoginResponse> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            // 1. External Authentication and Token Generation (Handled by AuthService)
            // This step validates the password hash and generates the JWT.
            string jwtToken = await _authService.LoginAsync(request.Email, request.Password);

            if (string.IsNullOrEmpty(jwtToken))
            {
                throw new Exception("Invalid credentials or user not found.");
            }

            // 2. Integration: Optional step to verify local profile exists or fetch additional claims
            // In a real system, the AuthService would handle all claims related to Role, LocalId, etc.

            // For this implementation, we assume the token generation (JWT signing) is successful.

            return new LoginResponse(jwtToken, "Login successful. Use token as Bearer.");
        }
    }
}