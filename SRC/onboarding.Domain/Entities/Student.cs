using Onboarding.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Reflection;
using static System.Net.Mime.MediaTypeNames;

namespace Onboarding.Domain.Entities
{
    public class Student : BaseEntity
    {
        // Personal Information
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; } // Assuming Gender is another simple enum

        // Contact Information
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        // Address Information
        public string ResidentialAddress { get; set; } = string.Empty;
        public NigerianStates StateOfOrigin { get; set; }
        public NigerianStates StateOfResidence { get; set; }

        // Admissions & System
        public string? StudentIdNumber { get; set; } // The generated school ID (e.g., 2025/JSS1/001)
        public AdmissionApplicationStatus Status { get; set; }

        // Navigation Properties (Relationships)
        public ICollection<ParentGuardian> ParentGuardians { get; set; } = new List<ParentGuardian>();

        // A Student can be created directly, or via an Application
        public Guid? ApplicationId { get; set; }
        public AdmissionApplication? Application { get; set; }
    }
}