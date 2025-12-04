using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.Interviews.Commands
{
    public class RecordInterviewOutcomeCommand : IRequest<bool>
    {
        public Guid InterviewId { get; set; }
        public bool IsSuccessful { get; set; }
        public string OutcomeNotes { get; set; } = string.Empty;
        public string StaffReportingId { get; set; } = string.Empty;
    }

    public class RecordInterviewOutcomeCommandHandler : IRequestHandler<RecordInterviewOutcomeCommand, bool>
    {
        private readonly IAdmissionApplicationRepository _admissionapplicationRepository;

        public RecordInterviewOutcomeCommandHandler(IAdmissionApplicationRepository admissionapplicationRepository)
        {
            _admissionapplicationRepository = admissionapplicationRepository;
        }

        public async Task<bool> Handle(RecordInterviewOutcomeCommand request, CancellationToken cancellationToken)
        {
            // IMPORTANT: Like with documents, we need a way to fetch the Interview entity easily.
            // Let's assume the IApplicationRepository is extended to handle Interview entities within the aggregate.

            var interview = await _admissionapplicationRepository.GetInterviewByIdAsync(request.InterviewId);

            if (interview == null || interview.Status != InterviewStatus.Scheduled) return false;

            // 1. Update the Interview status and outcome
            interview.IsSuccessful = request.IsSuccessful;
            interview.OutcomeNotes = request.OutcomeNotes;
            interview.CompletionTime = DateTime.UtcNow;
            interview.Status = InterviewStatus.Completed;

            // 2. Update Application Status based on outcome
            var application = interview.Application; // Navigation property on Interview entity is required for this line

            application.Status = request.IsSuccessful
                ? AdmissionApplicationStatus.OfferExtended // Move to the next stage
                : AdmissionApplicationStatus.Rejected; // End of the line for this application

            // 3. Persist changes (via repository that tracks the aggregate root, Application)
            await _admissionapplicationRepository.UpdateInterviewAndApplicationAsync(interview, application);

            // 4. Integration: Notify admission decision
            // await _notificationService.SendAdmissionDecision(application.Id, request.IsSuccessful);

            return true;
        }
    }
}