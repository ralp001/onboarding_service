using System;
using Onboarding.Domain.Enums;

namespace Onboarding.Domain.Entities
{
    // Tracks a parent/guardian's profile and links them to one or more students.
    public class ParentGuardian : BaseEntity
    {
        // Personal Information
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        // System Information
        public string? AccountId { get; set; } // The ID from the external Identity Service (essential for login)

        // Navigation Properties (Relationship to Students)
        public ICollection<StudentParentLink> StudentLinks { get; set; } = new List<StudentParentLink>();
    }
}