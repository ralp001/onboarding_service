using MediatR;
using System;
using Onboarding.Application.DTOs;
using Onboarding.Application.Interfaces; // Required for the IAdmissionApplicationRepository
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
// Required for AdmissionApplication entity

namespace Onboarding.Application.Features.AdmissionApplications.Commands // Renamed Namespace
{
    // 1. Command Definition (The Request)
    // Renamed command class for clarity
    public class SubmitAdmissionApplicationCommand : IRequest<Guid>
    {
        public NewAdmissionApplicationRequest ApplicationData { get; set; } = default!;
        public Guid ParentGuardianId { get; set; } // Added for user-driven flow
    }

    // 2. Command Handler (The Logic)
    // Renamed handler class for clarity
    public class SubmitAdmissionApplicationCommandHandler : IRequestHandler<SubmitAdmissionApplicationCommand, Guid>
    {
        // Renamed repository interface for consistency
        private readonly IAdmissionApplicationRepository _applicationRepository;
        // private readonly INotificationService _notificationService; // Integration point

        // Dependencies are injected via the constructor
        public SubmitAdmissionApplicationCommandHandler(IAdmissionApplicationRepository applicationRepository)
        {
            _applicationRepository = applicationRepository;
        }

        public async Task<Guid> Handle(SubmitAdmissionApplicationCommand request, CancellationToken cancellationToken)
        {
            // --- Mapping from DTO to Domain Entity ---
            // Renamed entity class used here:
            var application = new AdmissionApplication
            {
                ReferenceNumber = GenerateUniqueReference(), // Helper function to be implemented
                Status = AdmissionApplicationStatus.Submitted,

                // New required field for the user-driven flow:
                ParentGuardianId = request.ParentGuardianId,

                ProspectiveFirstName = request.ApplicationData.FirstName,
                ProspectiveLastName = request.ApplicationData.LastName,
                ProspectiveDateOfBirth = request.ApplicationData.DateOfBirth,
                // ... other fields ...
            };

            // --- Business Logic & Persistence ---
            var newApplication = await _applicationRepository.AddAsync(application);

            // --- Integration Point: Notify Payment Service for application fee ---
            // (In a real system, we'd raise a Domain Event here, e.g., 'AdmissionApplicationSubmittedEvent')

            // --- Integration Point: Notify Notification Service for confirmation ---
            // await _notificationService.SendConfirmationEmail(newApplication.Id); 

            return newApplication.Id;
        }

        // Dummy helper function for now
        private string GenerateUniqueReference() =>
            $"ADM-{DateTime.Now.Year}-{new Random().Next(1000, 9999)}";
    }
}