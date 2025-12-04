using System;
using Onboarding.Domain.Enums;

namespace Onboarding.Domain.Entities
{
    // Represents a system user who can log in (Parent, Staff)
    public class UserAccount : BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public string ExternalId { get; set; } = string.Empty; // ID from the central Identity Service
        public UserRole Role { get; set; } // Parent, Staff, Admin, etc.

        // Navigation Properties (Optional links based on Role)
        public Guid? ParentGuardianId { get; set; }
        public ParentGuardian? ParentGuardian { get; set; }

        public Guid? StaffProfileId { get; set; }
        public StaffProfile? StaffProfile { get; set; }
    }
}