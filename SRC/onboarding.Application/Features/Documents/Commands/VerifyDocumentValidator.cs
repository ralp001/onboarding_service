using FluentValidation;
using Onboarding.Application.Features.Documents.Commands;
using Onboarding.Domain.Enums;
using System;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    // Assuming the command is named VerifyDocumentCommand
    public class VerifyDocumentValidator : AbstractValidator<VerifyDocumentCommand>
    {
        public VerifyDocumentValidator()
        {
            RuleFor(c => c.DocumentId)
                .NotEmpty().WithMessage("Document ID is required for verification.")
                .Must(id => id != Guid.Empty).WithMessage("Document ID cannot be an empty GUID.");

            RuleFor(c => c.IsApproved)
                .NotNull().WithMessage("Verification status (Approved/Rejected) must be specified.");

            // Optional: If you track which admin performed the action via a UserId in the command
            // RuleFor(c => c.VerifierUserId).NotEmpty().WithMessage("Verifier user ID is required.");
        }
    }
}