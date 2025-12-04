namespace Onboarding.Domain.Enums
{
    public enum DocumentType
    {
        BirthCertificate = 1,
        PreviousResult = 2,
        PassportPhoto = 3,
        MedicalCertificate = 4,
        ParentID = 5,
        TransferCertificate = 6, // Required when transferring from another school
        Testimonial = 7, // School leaving certificate
        
    }
}