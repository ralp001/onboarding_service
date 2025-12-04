using System;

namespace Onboarding.Application.DTOs
{
    // DTO for initial application submission data
    public class NewAdmissionApplicationRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }
}