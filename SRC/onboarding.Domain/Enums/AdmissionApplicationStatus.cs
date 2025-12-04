namespace Onboarding.Domain.Enums
{
    public enum AdmissionApplicationStatus
    {
        Draft = 1,
        Submitted = 2,
        DocumentVerification = 3,
        InterviewScheduled = 4,
        InterviewCompleted = 5,
        OfferExtended = 6,
        Admitted = 7, // Successfully onboarded
        Rejected = 8,
        Withdrawn = 9
    }
}