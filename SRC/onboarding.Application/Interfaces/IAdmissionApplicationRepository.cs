using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    // Inherits GetByIdAsync, AddAsync, UpdateAsync, DeleteAsync from IRepository<Application>
    public interface IAdmissionApplicationRepository : IRepository<AdmissionApplication>
    {
        // Only specialized methods remain:
        Task<AdmissionApplication?> GetByReferenceNumberAsync(string referenceNumber);
        Task<List<AdmissionApplication>> GetAllByStatusAsync(AdmissionApplicationStatus status);

        // Methods added for Document/Interview (as they belong to this aggregate root)
        Task UpdateDocumentAsync(Document document);
        Task<Document?> GetDocumentByIdAsync(Guid documentId);
        Task<Interview?> GetInterviewByIdAsync(Guid interviewId);
        Task UpdateInterviewAndApplicationAsync(Interview interview, AdmissionApplication application);
    }
}