using System;
using Onboarding.Domain.Enums;

namespace Onboarding.Domain.Entities
{
    // Joining entity for the many-to-many relationship
    public class StudentParentLink : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = default!; // Navigation property

        public Guid ParentGuardianId { get; set; }
        public ParentGuardian ParentGuardian { get; set; } = default!; // Navigation property

        public RelationshipType RelationshipType { get; set; } // e.g., Mother, Father, Guardian, etc.
        public bool IsPrimaryContact { get; set; } // Flag for main communication channel
    }
}