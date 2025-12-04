namespace Onboarding.Domain.Enums
{
    public enum RelationshipType
    {
        Father = 1,
        Mother = 2,
        Guardian = 3,
        Other = 4, // For uncles, aunts, or other legally recognized caregivers
        Self = 5 // Could be used if a student is of adult age and applying themselves
    }
}