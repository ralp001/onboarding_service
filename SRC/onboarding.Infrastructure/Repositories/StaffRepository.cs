using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Infrastructure.Data;
using System.Threading.Tasks;

namespace Onboarding.Infrastructure.Repositories
{
    // Inherits common methods (Add, GetById, Update, Delete) from BaseRepository
    public class StaffRepository : BaseRepository<StaffProfile>, IStaffRepository
    {
        public StaffRepository(OnboardingDbContext context) : base(context)
        {
            // The base constructor handles setting up _context and _dbSet
        }

        // --- Specialized Methods Only ---

        /// <summary>
        /// Retrieves a StaffProfile entity using their unique Staff ID number.
        /// </summary>
        public async Task<StaffProfile?> GetByStaffIdNumberAsync(string staffIdNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(s => s.StaffIdNumber == staffIdNumber);
        }
    }
}