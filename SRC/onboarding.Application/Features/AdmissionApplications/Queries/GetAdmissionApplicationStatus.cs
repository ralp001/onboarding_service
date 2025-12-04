using MediatR;
using Onboarding.Application.DTOs;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.Applications.Queries
{
    // 1. Query Definition (The Request)
    public class GetApplicationStatusQuery : IRequest<ApplicationStatusDto?>
    {
        public string ReferenceNumber { get; set; } = string.Empty;
    }

    // DTO for just the status information (minimal data transfer)
    public class ApplicationStatusDto
    {
        public string ReferenceNumber { get; set; } = string.Empty;
        public AdmissionApplicationStatus Status { get; set; }
        public string StatusDescription { get; set; } = string.Empty;
    }

    // 2. Query Handler (The Logic)
    public class GetApplicationStatusQueryHandler : IRequestHandler<GetApplicationStatusQuery, ApplicationStatusDto?>
    {
        private readonly IAdmissionApplicationRepository _applicationRepository;

        public GetApplicationStatusQueryHandler(IAdmissionApplicationRepository applicationRepository)
        {
            _applicationRepository = applicationRepository;
        }

        public async Task<ApplicationStatusDto?> Handle(GetApplicationStatusQuery request, CancellationToken cancellationToken)
        {
            var application = await _applicationRepository.GetByReferenceNumberAsync(request.ReferenceNumber);

            if (application == null)
            {
                return null;
            }

            // Mapping from Entity to Status DTO
            return new ApplicationStatusDto
            {
                ReferenceNumber = application.ReferenceNumber,
                Status = application.Status,
                StatusDescription = application.Status.ToString() // Simple description for now
            };
        }
    }
}