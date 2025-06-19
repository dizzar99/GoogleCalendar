using Authorization.Application.Services.CSRFToken;
using Authorization.Application.UseCases.AuthCallback;
using Authorization.Application.UseCases.GenerateAuthUrl;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Authorization.Api.Controllers
{
	[ApiController]
	[Route("auth")]
	public class AuthController : ControllerBase
	{
		private readonly IMediator _mediator;
		private readonly ICSRFTokenService _csrfTokenService;

		public AuthController(IMediator mediator, ICSRFTokenService tokenService)
		{
			_mediator = mediator;
			_csrfTokenService = tokenService;
		}

		[HttpGet("url")]
		public async Task<IActionResult> GetAuthorizationUrl([FromQuery] string userId)
		{
			var csrfToken = _csrfTokenService.GenerateToken(userId);

			var query = new GenerateGoogleAuthUrlQuery(csrfToken);
			var authUrl = await _mediator.Send(query);

			return Ok(new { url = authUrl });
		}

		[HttpGet("callback")]
		public async Task<IActionResult> HandleCallback([FromQuery] string code, [FromQuery] string state)
		{
			if (_csrfTokenService.TryValidateToken(state, out string userId))
			{
				var command = new HandleGoogleCallbackCommand(code, userId);
				await _mediator.Send(command);

				return Ok("Google account linked successfully!");
			}

			return BadRequest("Url is malformed or expired");
		}
	}
}
