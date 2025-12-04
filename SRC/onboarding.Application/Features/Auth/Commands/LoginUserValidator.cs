using FluentValidation;

namespace Onboarding.Application.Features.Auth.Commands
{
    // Assuming the command is named LoginUserCommand
    public class LoginUserValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserValidator()
        {
            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("Email address is required for login.")
                .EmailAddress().WithMessage("A valid email format is required.");

            RuleFor(c => c.Password)
                .NotEmpty().WithMessage("Password is required for login.");
        }
    }
}