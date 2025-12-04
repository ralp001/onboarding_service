using MediatR;
using Microsoft.AspNetCore.Mvc;
using Onboarding.Application.Features.Interviews.Commands;

namespace Onboarding.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class InterviewsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InterviewsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Schedules a new interview for an application (Admin use).
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)] // Returns the Join Link
        public async Task<IActionResult> ScheduleInterview([FromBody] ScheduleInterviewCommand command)
        {
            var interviewLink = await _mediator.Send(command);

            return Ok(new { InterviewLink = interviewLink, Message = "Interview scheduled successfully." });
        }

        /// <summary>
        /// Records the outcome and decision of a completed interview (Admin use).
        /// </summary>
        [HttpPost("outcome")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RecordInterviewOutcome([FromBody] RecordInterviewOutcomeCommand command)
        {
            // In a real system, StaffReportingId would be pulled from the authenticated user.
            command.StaffReportingId = User.FindFirst("staffId")?.Value ?? "STF-001-ADMIN";

            var success = await _mediator.Send(command);

            if (!success)
            {
                return BadRequest("Interview recording failed. Check if the interview exists or is already completed.");
            }

            return NoContent();
        }
    }
}