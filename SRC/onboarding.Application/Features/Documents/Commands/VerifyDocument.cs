using MediatR;
using Onboarding.Domain.Enums;
using Onboarding.Application.Interfaces;

namespace Onboarding.Application.Features.Documents.Commands
{
    public class VerifyDocumentCommand : IRequest<bool>
    {
        public Guid DocumentId { get; set; }
        public bool IsVerified { get; set; }
        public bool IsApproved { get; set; }
        public string? RejectionReason { get; set; }
        public string VerifierStaffId { get; set; } = string.Empty; // Staff ID from the HR/User Service
    }

    public class VerifyDocumentCommandHandler : IRequestHandler<VerifyDocumentCommand, bool>
    {
        private readonly IAdmissionApplicationRepository _admissionapplicationRepository; // We'll update this to handle documents easily
        // We will need a way to find a document directly, let's assume IApplicationRepository can handle it for now

        public VerifyDocumentCommandHandler(IAdmissionApplicationRepository admissionapplicationRepository)
        {
            _admissionapplicationRepository = admissionapplicationRepository;
        }

        public async Task<bool> Handle(VerifyDocumentCommand request, CancellationToken cancellationToken)
        {
            // IMPORTANT: In a real system, you'd use a specific IDocumentRepository. 
            // For now, we'll fetch the whole Application (if possible) or update our repository to get a Document.

            // For simplicity and keeping the flow moving, let's assume we can get the document instance directly:
            var document = await _admissionapplicationRepository.GetDocumentByIdAsync(request.DocumentId);

            if (document == null) return false;

            document.IsVerified = request.IsVerified;
            document.VerificationDate = DateTime.UtcNow;
            document.VerifiedBy = request.VerifierStaffId;
            document.RejectionReason = request.IsVerified ? null : request.RejectionReason;

            // This update needs to be persisted. Since the Document is part of the Application aggregate,
            // we'll save changes via the DbContext (handled within the repository update method).
            await _admissionapplicationRepository.UpdateDocumentAsync(document);

            // Logic to check if ALL documents for the Application are verified and update ApplicationStatus:
            // if (application.Documents.All(d => d.IsVerified)) { application.Status = ApplicationStatus.InterviewScheduled; }

            return true;
        }
    }
}