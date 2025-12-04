using Microsoft.EntityFrameworkCore;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Infrastructure.Data;
using System.Threading.Tasks;

namespace Onboarding.Infrastructure.Repositories
{
    // Inherits common methods (Add, GetById, Update, Delete) from BaseRepository
    public class StudentRepository : BaseRepository<Student>, IStudentRepository
    {
        public StudentRepository(OnboardingDbContext context) : base(context)
        {
            // The base constructor handles setting up _context and _dbSet
        }

        // --- Specialized Methods Only ---

        /// <summary>
        /// Retrieves a Student entity using their unique system-generated ID number.
        /// </summary>
        public async Task<Student?> GetByStudentIdNumberAsync(string studentIdNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(s => s.StudentIdNumber == studentIdNumber);
        }
    }
}