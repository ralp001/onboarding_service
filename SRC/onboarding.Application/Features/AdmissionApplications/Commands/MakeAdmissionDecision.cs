using MediatR;
using Onboarding.Application.Interfaces;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;

namespace Onboarding.Application.Features.Applications.Commands
{
    public class MakeAdmissionDecisionCommand : IRequest<Guid> // Returns the new Student ID
    {
        public Guid ApplicationId { get; set; }
        public bool IsAdmitted { get; set; }
        public string DecisionNotes { get; set; } = string.Empty;
        public string AdminStaffId { get; set; } = string.Empty;
    }

    public class MakeAdmissionDecisionCommandHandler : IRequestHandler<MakeAdmissionDecisionCommand, Guid>
    {
        private readonly IAdmissionApplicationRepository _admissionapplicationRepository;
        private readonly IStudentRepository _studentRepository;
        // private readonly IAcademicServiceIntegration _academicService; // Integration Point
        // private readonly INotificationService _notificationService; // Integration Point

        public MakeAdmissionDecisionCommandHandler(IAdmissionApplicationRepository admissionapplicationRepository, IStudentRepository studentRepository)
        {
            _admissionapplicationRepository = admissionapplicationRepository;
            _studentRepository = studentRepository;
        }

        public async Task<Guid> Handle(MakeAdmissionDecisionCommand request, CancellationToken cancellationToken)
        {
            var application = await _admissionapplicationRepository.GetByIdAsync(request.ApplicationId);

            if (application == null || application.Status != AdmissionApplicationStatus.OfferExtended)
            {
                throw new Exception($"Application {request.ApplicationId} not ready for final decision or not found.");
            }

            if (request.IsAdmitted)
            {
                // 1. Update Application Status
                application.Status = AdmissionApplicationStatus.Admitted;

                // 2. Create the Final Student Entity (using prospective data)
                var newStudent = new Student
                {
                    // Copy core data from the application
                    FirstName = application.ProspectiveFirstName,
                    LastName = application.ProspectiveLastName,
                    DateOfBirth = application.ProspectiveDateOfBirth,
                    Email = "", // Assume email/phone are extracted from the application process
                    PhoneNumber = "",
                    // Generate System ID
                    StudentIdNumber = GenerateStudentId(application.ProspectiveDateOfBirth),
                    Status = application.Status,
                    ApplicationId = application.Id,
                    Application = application // Link back to the original application
                };

                // 3. Persist the new Student record
                var student = await _studentRepository.AddAsync(newStudent);

                // 4. Update Application with the new Student link
                application.AdmittedStudent = student;

                // 5. Integration: Notify Academic Service to create academic records
                // await _academicService.CreateAcademicRecord(student.Id, student.StudentIdNumber);

                // 6. Integration: Notify Notification Service (e.g., "Congratulations!")
                // await _notificationService.SendAdmissionConfirmation(student.Id);

                await _admissionapplicationRepository.UpdateAsync(application);
                return student.Id;
            }
            else
            {
                // Application rejected after offer extended
                application.Status = AdmissionApplicationStatus.Rejected;
                await _admissionapplicationRepository.UpdateAsync(application);

                // Integration: Notify Notification Service (e.g., "Regretfully...")
                // await _notificationService.SendRejectionNotice(application.Id);

                return Guid.Empty;
            }
        }

        // Simple helper to generate a unique, human-readable ID
        private string GenerateStudentId(DateTime dob) =>
            $"STD-{dob.Year}-{new Random().Next(10000, 99999)}";
    }
}