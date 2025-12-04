using FluentValidation;
using System;

namespace Onboarding.Application.Features.Staff.Commands
{
    // Assuming the command is named RegisterStaffProfileCommand
    public class RegisterStaffProfileValidator : AbstractValidator<RegisterStaffProfileCommand>
    {
        public RegisterStaffProfileValidator()
        {
            RuleFor(c => c.FirstName).NotEmpty().WithMessage("First name is required.");
            RuleFor(c => c.LastName).NotEmpty().WithMessage("Last name is required.");

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.");

            RuleFor(c => c.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long.");

            RuleFor(c => c.Department)
                .NotEmpty().WithMessage("Staff Department is required.");

            RuleFor(c => c.DateOfEmployment)
                .Must(date => date <= DateTime.Today).WithMessage("Date of employment cannot be in the future.");
        }
    }
}