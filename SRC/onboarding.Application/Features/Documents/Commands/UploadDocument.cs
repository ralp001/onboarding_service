using MediatR;
using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
using Onboarding.Application.Interfaces;

namespace Onboarding.Application.Features.Documents.Commands
{
    public class UploadDocumentCommand : IRequest<Guid>
    {
        public Guid ApplicationId { get; set; }
        public DocumentType DocumentType { get; set; }
        public string FileName { get; set; } = string.Empty;
        public Stream FileStream { get; set; } = default!; // The file content
        public long FileSize { get; set; }
    }

    public class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand, Guid>
    {
        private readonly IAdmissionApplicationRepository _admissionapplicationRepository;
        private readonly IDocumentStorageService _storageService;

        public UploadDocumentCommandHandler(IAdmissionApplicationRepository admissionapplicationRepository, IDocumentStorageService storageService)
        {
            _admissionapplicationRepository = admissionapplicationRepository;
            _storageService = storageService;
        }

        public async Task<Guid> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
        {
            var application = await _admissionapplicationRepository.GetByIdAsync(request.ApplicationId);

            if (application == null)
            {
                throw new Exception($"Application with ID {request.ApplicationId} not found.");
            }

            // 1. Upload file to MinIO storage
            string minioPath = await _storageService.UploadDocumentAsync(
                request.ApplicationId,
                request.DocumentType,
                request.FileStream,
                request.FileName);

            // 2. Create and persist the Document entity
            var document = new Document
            {
                ApplicationId = request.ApplicationId,
                DocumentName = request.FileName,
                Type = request.DocumentType,
                MinIOPath = minioPath,
                IsVerified = false,
                // Automatically set ExpiryDate for certain types if needed (business rule)
            };

            // Since Document is a child of Application, we add it to the collection and update the application
            application.Documents.Add(document);
            await _admissionapplicationRepository.UpdateAsync(application);

            return document.Id;
        }
    }
}