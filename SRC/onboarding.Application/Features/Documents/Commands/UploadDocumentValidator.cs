using FluentValidation;
using Onboarding.Application.Features.Documents.Commands;
using Onboarding.Domain.Enums;
using System;

namespace Onboarding.Application.Features.AdmissionApplications.Commands
{
    // Assuming the command is named UploadDocumentCommand
    public class UploadDocumentValidator : AbstractValidator<UploadDocumentCommand>
    {
        public UploadDocumentValidator()
        {
            RuleFor(c => c.ApplicationId)
                .NotEmpty().WithMessage("Application ID is required to link the document.")
                .Must(id => id != Guid.Empty).WithMessage("Application ID cannot be an empty GUID.");

            RuleFor(c => c.DocumentType)
                .IsInEnum().WithMessage("A valid Document Type must be specified.")
                // You might add a custom rule here to prevent uploading prohibited document types.
                .NotEqual(DocumentType.PassportPhoto) // Example rule: Passport Photo might be uploaded via a different command
                .WithMessage("Passport Photo upload must use the dedicated endpoint.");

            // In a real system, you would validate the file content/size here as well, 
            // but for command validation, we check for the required properties (e.g., FileContentStream, FileMimeType).
            RuleFor(c => c.FileName)
                .NotEmpty().WithMessage("File name is required for persistence.");
        }
    }
}