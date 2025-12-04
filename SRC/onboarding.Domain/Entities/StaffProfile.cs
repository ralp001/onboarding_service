using System;

namespace Onboarding.Domain.Entities
{
    // Tracks a staff member's profile for HR/Onboarding purposes
    public class StaffProfile : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string StaffIdNumber { get; set; } = string.Empty; // System-generated ID
        public DateTime DateOfEmployment { get; set; }
        public string Department { get; set; } = string.Empty;

        // Navigation Property: Link back to the login account
        public Guid UserAccountId { get; set; }
        public UserAccount UserAccount { get; set; } = default!;
    }
}