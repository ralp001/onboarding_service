using MediatR;
using Microsoft.AspNetCore.Mvc;
using Onboarding.Application.Features.Documents.Commands;
using Onboarding.Domain.Enums;

namespace Onboarding.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DocumentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Uploads a document for a specific student application.
        /// </summary>
        [HttpPost("{applicationId}")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<IActionResult> UploadDocument(Guid applicationId, [FromForm] DocumentType type, IFormFile file)
        {
            // IFormFile provides stream access, file name, and size
            if (file == null || file.Length == 0)
            {
                return BadRequest("File must be provided.");
            }

            using (var stream = file.OpenReadStream())
            {
                var command = new UploadDocumentCommand
                {
                    ApplicationId = applicationId,
                    DocumentType = type,
                    FileName = file.FileName,
                    FileStream = stream,
                    FileSize = file.Length
                };

                var documentId = await _mediator.Send(command);
                return CreatedAtAction(nameof(VerifyDocument), new { documentId = documentId }, documentId);
            }
        }

        /// <summary>
        /// Verifies or rejects a specific document (Admin use).
        /// </summary>
        [HttpPost("verify/{documentId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerifyDocument(Guid documentId, [FromForm] bool isVerified, [FromForm] string? rejectionReason)
        {
            // In a real system, the VerifierStaffId would come from the authenticated user context.
            var verifierStaffId = "STF-001-ADMIN";

            var command = new VerifyDocumentCommand
            {
                DocumentId = documentId,
                IsVerified = isVerified,
                RejectionReason = rejectionReason,
                VerifierStaffId = verifierStaffId
            };

            var success = await _mediator.Send(command);

            if (!success)
            {
                return BadRequest("Document verification failed. Document not found or error occurred.");
            }

            // HTTP 204 No Content is standard for a successful update without a body
            return NoContent();
        }
    }
}