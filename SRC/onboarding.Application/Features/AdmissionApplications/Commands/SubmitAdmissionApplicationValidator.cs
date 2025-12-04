using FluentValidation;
using Onboarding.Application.Features.AdmissionApplications.Commands;
using System;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    public class SubmitAdmissionApplicationValidator : AbstractValidator<SubmitAdmissionApplicationCommand>
    {
        public SubmitAdmissionApplicationValidator()
        {
            RuleFor(c => c.ApplicationData.FirstName)
                .NotEmpty().WithMessage("First Name is required.")
                .MaximumLength(50).WithMessage("First Name must not exceed 50 characters.");

            RuleFor(c => c.ApplicationData.DateOfBirth)
                .LessThan(DateTime.Today.AddYears(-5)).WithMessage("Applicant must be at least 5 years old.")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Date of Birth cannot be in the future.");

            RuleFor(c => c.ParentGuardianId)
                .NotEmpty().WithMessage("Parent/Guardian ID is required for submission.");

            // Note: Validation for email format/other fields would be added here.
        }
    }
}