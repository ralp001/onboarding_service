using MediatR;
using Microsoft.AspNetCore.Mvc;
using Onboarding.Application.DTOs;
using Onboarding.Application.Features.AdmissionApplications.Commands;
using Onboarding.Application.Features.Applications.Commands;
using Onboarding.Application.Features.Applications.Queries;

namespace Onboarding.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AdmissionApplicationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        // IMediator is injected thanks to the setup in Program.cs
        public AdmissionApplicationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Submits a new student admission application.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<IActionResult> SubmitApplication([FromBody] NewAdmissionApplicationRequest request)
        {
            var command = new SubmitAdmissionApplicationCommand { ApplicationData = request };

            // Send the command to MediatR, which finds and executes SubmitApplicationCommandHandler
            var applicationId = await _mediator.Send(command);

            // Returns 201 Created with the location of the new resource
            return CreatedAtAction(nameof(GetApplicationStatus), new { referenceNumber = "APP-2025-XXXX" }, applicationId);
            // Note: We need the actual reference number for the CreatedAtAction endpoint, 
            // but for simplicity here we return the GUID. We'll update this when the handler is refined.
        }

        /// <summary>
        /// Makes the final admission decision and creates the official Student record if approved (Admin use).
        /// </summary>
        [HttpPost("decide")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> MakeAdmissionDecision([FromBody] MakeAdmissionDecisionCommand command)
        {
            // The AdminStaffId should come from the authenticated user context
            command.AdminStaffId = User.FindFirst("staffId")?.Value ?? "STF-001-DECISION-MAKER";

            try
            {
                var studentId = await _mediator.Send(command);

                if (studentId == Guid.Empty)
                {
                    return Ok("Application successfully moved to Rejected status.");
                }

                return Ok(new { StudentId = studentId, Message = "Student admitted and profile created." });
            }
            catch (Exception ex)
            {
                // Central exception handling should catch this, but for simplicity:
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Retrieves the status of an application using its reference number.
        /// </summary>
        [HttpGet("{referenceNumber}")]
        [ProducesResponseType(typeof(ApplicationStatusDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetApplicationStatus(string referenceNumber)
        {
            var query = new GetApplicationStatusQuery { ReferenceNumber = referenceNumber };

            // Send the query to MediatR, which finds and executes GetApplicationStatusQueryHandler
            var status = await _mediator.Send(query);

            if (status == null)
            {
                return NotFound($"Application with reference number '{referenceNumber}' not found.");
            }

            return Ok(status);
        }
    }
}