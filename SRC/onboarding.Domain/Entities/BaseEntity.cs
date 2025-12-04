using System;

namespace Onboarding.Domain.Entities
{
    // A common base class for all entities to ensure they have a primary key and audit fields.
    public abstract class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? LastModifiedDate { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // The submission date (for AdmissionApplication)
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}