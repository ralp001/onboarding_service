using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.Parents.Commands
{
    public class RegisterParentAndLinkToAdmissionApplicationCommand : IRequest<Guid>
    {
        public Guid ApplicationId { get; set; } // Student's application to link to
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // For account creation
        public RelationshipType RelationshipType { get; set; }
        public bool IsPrimaryContact { get; set; }
    }

    public class RegisterParentAndLinkToAdmissionApplicationCommandHandler : IRequestHandler<RegisterParentAndLinkToAdmissionApplicationCommand, Guid>
    {
        private readonly IAdmissionApplicationRepository _admissionapplicationRepository;
        private readonly IParentRepository _parentRepository; // New repository required!
        private readonly IIdentityService _identityService;

        public RegisterParentAndLinkToAdmissionApplicationCommandHandler(IAdmissionApplicationRepository admissionapplicationRepository, IParentRepository parentRepository, IIdentityService identityService)
        {
            _admissionapplicationRepository = admissionapplicationRepository;
            _parentRepository = parentRepository;
            _identityService = identityService;
        }

        public async Task<Guid> Handle(RegisterParentAndLinkToAdmissionApplicationCommand request, CancellationToken cancellationToken)
        {
            var application = await _admissionapplicationRepository.GetByIdAsync(request.ApplicationId);

            if (application == null)
            {
                throw new Exception($"Application {request.ApplicationId} not found.");
            }

            // 1. Create Account in Identity Service (External Call)
            // This is crucial for their eventual login to the parent portal.
            string identityAccountId = await _identityService.CreateParentAccountAsync(
                request.Email,
                request.Password,
                request.FirstName,
                request.LastName);

            // 2. Create ParentGuardian Profile
            var parent = new ParentGuardian
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                AccountId = identityAccountId // Link the local profile to the external account
            };

            var newParent = await _parentRepository.AddAsync(parent);

            // 3. Link the ParentGuardian to the Student (via the Application/Student Link)
            // Note: Since the student entity only exists after admission, 
            // the initial link will likely be stored temporarily or done after admission.
            // For now, let's assume we link to the Student profile if it exists, otherwise, we'll wait.
            // For MVP, we will only create the parent profile here. Linking will be done in the final admission step.

            // Since this is the Onboarding service, let's create a *temporary* ParentLink and finalize it later.

            // For this iteration, we only save the ParentGuardian profile.
            // The actual linking logic (StudentParentLink creation) is complex and better done post-admission.

            // The main outcome is the ParentGuardian profile ID
            return newParent.Id;
        }
    }
}