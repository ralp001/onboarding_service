using MediatR;
using Microsoft.AspNetCore.Mvc;
using Onboarding.Application.Features.Staff.Commands;

namespace Onboarding.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StaffController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Registers a new staff member profile and provisions their system account (Admin/HR use).
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<IActionResult> RegisterStaffProfile([FromBody] RegisterStaffProfileCommand command)
        {
            var staffId = await _mediator.Send(command);

            return CreatedAtAction(nameof(RegisterStaffProfile), new { id = staffId }, staffId);
        }
    }
}