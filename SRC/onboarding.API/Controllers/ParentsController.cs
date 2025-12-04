using MediatR;
using Microsoft.AspNetCore.Mvc;
using Onboarding.Application.Features.Parents.Commands;

namespace Onboarding.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ParentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ParentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Registers a new Parent/Guardian account and links them to an application.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<IActionResult> RegisterParent([FromBody] RegisterParentAndLinkToAdmissionApplicationCommand command)
        {
            var parentId = await _mediator.Send(command);

            return CreatedAtAction(nameof(RegisterParent), new { id = parentId }, parentId);
        }
    }
}