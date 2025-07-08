using Microsoft.AspNetCore.Mvc;
using Shared.BackgroundProcessing;
using TicketDetailsExtractor.Services;

namespace TicketDetailsExtractor.Controllers
{
	[ApiController]
	[Route("audio")]
	public class AudioController(IBackgroundTaskQueue _taskQueue) : ControllerBase
	{
		[HttpPost("extract")]
		public async Task<IActionResult> ExtractTicketDetailsBackgound([FromForm] IFormFile voiceMessage)
		{
			if (voiceMessage == null || voiceMessage.Length == 0)
			{
				return BadRequest("No file was uploaded or the file is empty.");
			}

			byte[] fileContent = await voiceMessage.ToArray();

			var guid = await _taskQueue.EnqueueTask(async (scope, token) =>
			{
				var voiceProcessingService = scope.ServiceProvider.GetRequiredService<IVoiceMessageProcessingService>();

				return await voiceProcessingService.ExtractDetails(fileContent);
			});

			return Accepted(new
			{
				result = guid
			});
		}
	}
}
