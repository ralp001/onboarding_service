using Onboarding.Domain.Enums;
using System;
using static System.Net.Mime.MediaTypeNames;

namespace Onboarding.Domain.Entities
{
    // The Interview entity tracks the scheduling and outcome of an applicant's interview.
    public class Interview : BaseEntity
    {
        // Foreign Key to link back to the Application
        public Guid ApplicationId { get; set; }
        public AdmissionApplication Application { get; set; } = default!; // Navigation property

        // Interview Details
        public DateTime ScheduledTime { get; set; }
        public string InterviewerStaffId { get; set; } = string.Empty; // Staff conducting the interview
        public string InterviewerName { get; set; } = string.Empty;
        public string InterviewLink { get; set; } = string.Empty; // URL for Daily.co or similar

        public InterviewStatus Status { get; set; } // e.g., Scheduled, Completed, Cancelled

        // Outcome
        public bool IsSuccessful { get; set; }
        public string? OutcomeNotes { get; set; }
        public DateTime? CompletionTime { get; set; }
    }
}