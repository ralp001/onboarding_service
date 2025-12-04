using Onboarding.Domain.Entities;
using Onboarding.Domain.Enums;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    // Contract for interacting with the external file storage (MinIO)
    public interface IDocumentStorageService
    {
        // Stores the file content and returns the unique path/name
        Task<string> UploadDocumentAsync(Guid applicationId, DocumentType type, Stream fileStream, string fileName);

        // Retrieves a document stream
        Task<(Stream Stream, string ContentType)> GetDocumentAsync(string minioPath);

        // Deletes a document
        Task DeleteDocumentAsync(string minioPath);
    }
}