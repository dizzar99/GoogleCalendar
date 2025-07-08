using Microsoft.AspNetCore.Mvc;
using Shared.BackgroundProcessing;

namespace TicketDetailsExtractor.Controllers
{
	[ApiController]
	[Route("result")]
	public class ResultController : ControllerBase
	{
		private readonly IBackgroundTaskManager _backgroundTaskManager;

		public ResultController(IBackgroundTaskManager backgroundTaskManager)
		{
			_backgroundTaskManager = backgroundTaskManager;
		}

		/// <summary>
		/// Returns result of a background task
		/// </summary>
		[HttpGet("{requestId:guid}")]
		public IActionResult GetResult([FromRoute] Guid requestId)
		{
			var taskResult = _backgroundTaskManager.GetTaskResult(requestId);

			return Ok(taskResult);
		}
	}
}
