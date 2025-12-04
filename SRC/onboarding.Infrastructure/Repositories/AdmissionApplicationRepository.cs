using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
using Onboarding.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Onboarding.Infrastructure.Repositories
{
    // Now inherits BaseRepository<AdmissionApplication> and implements IAdmissionApplicationRepository
    public class AdmissionApplicationRepository : BaseRepository<AdmissionApplication>, IAdmissionApplicationRepository
    {
        // Base constructor handles setting up _context and _dbSet
        public AdmissionApplicationRepository(OnboardingDbContext context) : base(context)
        {
        }

        // --- Existing Specialized Read Methods (from previous steps) ---

        public async Task<AdmissionApplication?> GetByReferenceNumberAsync(string referenceNumber)
        {
            return await _dbSet.FirstOrDefaultAsync(a => a.ReferenceNumber == referenceNumber);
        }

        public async Task<List<AdmissionApplication>> GetAllByStatusAsync(AdmissionApplicationStatus status)
        {
            return await _dbSet.Where(a => a.Status == status).ToListAsync();
        }

        // --- Implementation of NEW Document and Interview Methods ---

        public async Task<Document?> GetDocumentByIdAsync(Guid documentId)
        {
            // Use DbContext's Set<T> to access the Document DbSet directly
            return await _context.Set<Document>().FindAsync(documentId);
        }

        public async Task UpdateDocumentAsync(Document document)
        {
            // Mark the entity state as modified and save changes
            _context.Entry(document).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task<Interview?> GetInterviewByIdAsync(Guid interviewId)
        {
            // Retrieve the Interview, ensuring its parent Application is loaded
            return await _context.Set<Interview>()
                .Include(i => i.Application) // Essential for the handler to update application status
                .FirstOrDefaultAsync(i => i.Id == interviewId);
        }

        public async Task UpdateInterviewAndApplicationAsync(Interview interview, AdmissionApplication application)
        {
            // Mark both entities as modified since their state changes together
            _context.Entry(interview).State = EntityState.Modified;
            _context.Entry(application).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}