using Onboarding.Domain.Entities;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    // Inherits common methods from IRepository<StaffProfile>
    public interface IStaffRepository : IRepository<StaffProfile>
    {
        // Only specialized methods remain:
        Task<StaffProfile?> GetByStaffIdNumberAsync(string staffIdNumber);
    }
}