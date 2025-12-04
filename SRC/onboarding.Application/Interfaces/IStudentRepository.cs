using Onboarding.Domain.Entities;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    // Inherits common methods from IRepository<Student>
    public interface IStudentRepository : IRepository<Student>
    {
        // Only specialized methods remain:
        Task<Student?> GetByStudentIdNumberAsync(string studentIdNumber);
    }
}