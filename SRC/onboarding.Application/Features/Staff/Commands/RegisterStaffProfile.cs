using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.Staff.Commands
{
    public class RegisterStaffProfileCommand : IRequest<Guid> // Returns the new Staff ID
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // For account creation
        public DateTime DateOfEmployment { get; set; }
        public string Department { get; set; } = string.Empty;
    }

    public class RegisterStaffProfileCommandHandler : IRequestHandler<RegisterStaffProfileCommand, Guid>
    {
        private readonly IStaffRepository _staffRepository;
        private readonly IUserAccountRepository _userAccountRepository;
        private readonly IIdentityService _identityService; // External Identity System

        public RegisterStaffProfileCommandHandler(IStaffRepository staffRepository, IUserAccountRepository userAccountRepository, IIdentityService identityService)
        {
            _staffRepository = staffRepository;
            _userAccountRepository = userAccountRepository;
            _identityService = identityService;
        }

        public async Task<Guid> Handle(RegisterStaffProfileCommand request, CancellationToken cancellationToken)
        {
            // 1. Create Account in External Identity Service
            string identityAccountId = await _identityService.CreateParentAccountAsync( // Reusing the same method for staff registration
                request.Email, request.Password, request.FirstName, request.LastName);

            // 2. Create Local UserAccount
            var userAccount = new UserAccount
            {
                Email = request.Email,
                ExternalId = identityAccountId,
                Role = UserRole.Staff
            };

            var newUserAccount = await _userAccountRepository.AddAsync(userAccount);

            // 3. Create Staff Profile
            var staffProfile = new StaffProfile
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfEmployment = request.DateOfEmployment,
                Department = request.Department,
                StaffIdNumber = GenerateStaffId(), // Generate a unique staff ID
                UserAccountId = newUserAccount.Id,
                UserAccount = newUserAccount
            };

            var newStaff = await _staffRepository.AddAsync(staffProfile);

            // 4. Link UserAccount to StaffProfile (update the UserAccount)
            newUserAccount.StaffProfileId = newStaff.Id;
            await _userAccountRepository.UpdateAsync(newUserAccount);

            // 5. Integration: Notify HR Service of new staff hire (future step)

            return newStaff.Id;
        }

        private string GenerateStaffId() =>
            $"STF-{DateTime.Now.Year}-{new Random().Next(100, 999)}";
    }
}