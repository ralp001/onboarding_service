using Onboarding.Domain.Enums;

namespace Onboarding.Domain.Entities
{
    public class Document : BaseEntity
    {
        public Guid ApplicationId { get; set; }
        public AdmissionApplication Application { get; set; } = default!; // Navigation property back to the application

        public string DocumentName { get; set; } = string.Empty;
        public DocumentType Type { get; set; } // Assuming DocumentType is another simple enum
        public string MinIOPath { get; set; } = string.Empty; // Path in the MinIO file storage

        // Verification Workflow Fields
        public bool IsVerified { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? VerificationDate { get; set; }
        public string? RejectionReason { get; set; }

        // For documents like medical certificates or previous results that might expire
        public DateTime? ExpiryDate { get; set; }
    }
}