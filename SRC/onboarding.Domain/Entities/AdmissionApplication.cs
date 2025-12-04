using Onboarding.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Onboarding.Domain.Entities
{
    // Renamed from 'Application' to 'AdmissionApplication' to avoid namespace conflict
    public class AdmissionApplication : BaseEntity
    {
        public string ReferenceNumber { get; set; } = string.Empty;
        public AdmissionApplicationStatus Status { get; set; } = AdmissionApplicationStatus.Submitted;

        // Prospective Student Info (used before official Student record is created)
        public string ProspectiveFirstName { get; set; } = string.Empty;
        public string ProspectiveLastName { get; set; } = string.Empty;
        public DateTime ProspectiveDateOfBirth { get; set; }

        // Navigation Properties
        public ICollection<Document> Documents { get; set; } = new List<Document>();
        public ICollection<Interview> Interviews { get; set; } = new List<Interview>();

        // Link to the Parent/Guardian who submitted it (via UserAccount or direct ParentId)
        public Guid ParentGuardianId { get; set; }
        public ParentGuardian ParentGuardian { get; set; } = default!;

        // Link to the official Student record (only populated if Status is Admitted)
        public Student? AdmittedStudent { get; set; }
    }
}