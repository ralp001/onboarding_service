using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.Interviews.Commands
{
    public class ScheduleInterviewCommand : IRequest<string> // Returns the Interview Link
    {
        public Guid ApplicationId { get; set; }
        public DateTime ScheduledTime { get; set; }
        public string InterviewerStaffId { get; set; } = string.Empty;
        public string InterviewerName { get; set; } = string.Empty;
    }

    public class ScheduleInterviewCommandHandler : IRequestHandler<ScheduleInterviewCommand, string>
    {
        private readonly IAdmissionApplicationRepository _admissionapplicationRepository;
        private readonly IVideoConferenceService _videoService;
        // private readonly INotificationService _notificationService; // To notify applicant

        public ScheduleInterviewCommandHandler(IAdmissionApplicationRepository admissionapplicationRepository, IVideoConferenceService videoService)
        {
            _admissionapplicationRepository = admissionapplicationRepository;
            _videoService = videoService;
        }

        public async Task<string> Handle(ScheduleInterviewCommand request, CancellationToken cancellationToken)
        {
            var application = await _admissionapplicationRepository.GetByIdAsync(request.ApplicationId);

            if (application == null)
            {
                throw new Exception($"Application {request.ApplicationId} not found.");
            }

            // 1. Create the external video room link
            var (joinUrl, roomId) = await _videoService.CreateMeetingRoomAsync(request.ApplicationId, request.ScheduledTime);

            // 2. Create the Interview Domain Entity
            var interview = new Interview
            {
                ApplicationId = application.Id,
                ScheduledTime = request.ScheduledTime,
                InterviewerStaffId = request.InterviewerStaffId,
                InterviewerName = request.InterviewerName,
                InterviewLink = joinUrl,
                Status = InterviewStatus.Scheduled
            };

            // 3. Update Domain: Add the interview and update status
            application.Interviews.Add(interview);
            application.Status = AdmissionApplicationStatus.InterviewScheduled;

            await _admissionapplicationRepository.UpdateAsync(application);

            // 4. Integration: Notify student/parent with the link, time, and instructions
            // await _notificationService.SendInterviewScheduledNotification(application.Id, interview.ScheduledTime, joinUrl);

            return joinUrl;
        }
    }
}