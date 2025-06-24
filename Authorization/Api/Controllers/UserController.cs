using Authorization.Application.UseCases.GetAccessToken;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Authorization.Api.Controllers
{
	[ApiController]
	[Route("users")]
	public class UserController : ControllerBase
	{
		private readonly ISender _sender;

		public UserController(ISender sender)
		{
			_sender = sender;
		}

		[ServiceFilter<ApiKeyAttribute>]
		[HttpGet("{userId}/accessToken")]
		public async Task<IActionResult> GetAccessToken([FromRoute] string userId)
		{
			var query = new GetAccessTokenQuery(userId);
			var accessToken = await _sender.Send(query);

			return Ok(new { accessToken });
		}
	}
}
