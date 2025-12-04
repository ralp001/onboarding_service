namespace Onboarding.Domain.Enums
{
    public enum InterviewStatus
    {
        Scheduled = 1,
        Completed = 2,
        Cancelled = 3,
        Rescheduled = 4 // Added for completeness, allowing the admin to update a missed interview
    }
}