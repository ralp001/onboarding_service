using Onboarding.Domain.Enums;
using System;

namespace Onboarding.Application.DTOs
{
    public class AdmissionApplicationDto
    {
        public Guid Id { get; set; }
        public string ReferenceNumber { get; set; } = string.Empty;
        public DateTime SubmissionDate { get; set; }
        public AdmissionApplicationStatus Status { get; set; }

        public string ProspectiveFirstName { get; set; } = string.Empty;
        public string ProspectiveLastName { get; set; } = string.Empty;
        public DateTime ProspectiveDateOfBirth { get; set; }
    }
}