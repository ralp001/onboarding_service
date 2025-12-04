using MediatR;
using Microsoft.AspNetCore.Mvc;
using Onboarding.Application.Features.Auth.Commands;

namespace Onboarding.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Handles user login, validates credentials, and returns a JWT Bearer token.
        /// </summary>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            try
            {
                var response = await _mediator.Send(command);
                return Ok(response);
            }
            catch (Exception ex)
            {
                // Custom exception handling for authentication failures would be here.
                return Unauthorized(new { Message = "Authentication failed: " + ex.Message });
            }
        }
    }
}