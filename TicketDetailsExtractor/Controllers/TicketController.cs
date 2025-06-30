using Microsoft.AspNetCore.Mvc;
using Shared.BackgroundEvents;
using Shared.BackgroundProcessing;
using Shared.BackgroundProcessing.Results;
using TicketDetailsExtractor.Services;

namespace TicketDetailsExtractor.Controllers
{
	[ApiController]
	[Route("tickets")]
	public class TicketController : ControllerBase
	{
		private readonly IBackgroundTaskQueue _backgroundTaskQueue;
		private readonly IBackgroundTaskManager _backgroundTaskManager;
		private readonly WebhookRegistry _webhookRegistry;

		public TicketController(IBackgroundTaskQueue taskQueue, IBackgroundTaskManager taskManager, WebhookRegistry registry)
		{
			_backgroundTaskManager = taskManager;
			_backgroundTaskQueue = taskQueue;
			_webhookRegistry = registry;
		}

		/// <summary>
		/// Accepts a file (PDF) and extracts event details from it.
		/// </summary>
		/// <param name="ticketFile">The uploaded ticket file (PDF).</param>
		/// <returns>Extracted event details (Name, Date/Time, Place).</returns>
		[HttpPost("extract")]
		public async Task<IActionResult> ExtractTicketDetailsBackgound([FromForm] IFormFile ticketFile)
		{
			// Validate the uploaded file
			if (ticketFile == null || ticketFile.Length == 0)
			{
				return BadRequest("No file was uploaded or the file is empty.");
			}

			if (!ticketFile.ContentType.Equals("application/pdf", System.StringComparison.OrdinalIgnoreCase))
			{
				return BadRequest("Only PDF files are supported.");
			}

			byte[] fileContent;
			using (var memoryStream = new MemoryStream())
			{
				await ticketFile.CopyToAsync(memoryStream);
				fileContent = memoryStream.ToArray();
			}

			var guid = await _backgroundTaskQueue.EnqueueTask(async (scope, token) =>
			{
				var ticketProcessingService = scope.ServiceProvider.GetRequiredService<ITicketProcessingService>();

				return await ticketProcessingService.ExtractEventDetailsAsync(fileContent);
			});

			return Accepted(guid);
		}

		/// <summary>
		/// Accepts a file (PDF) and extracts event details from it.
		/// </summary>
		/// <param name="ticketFile">The uploaded ticket file (PDF).</param>
		/// <returns>Extracted event details (Name, Date/Time, Place).</returns>
		[HttpGet("result/{requestId:guid}")]
		public IActionResult GetResult([FromRoute] Guid requestId)
		{
			var taskResult = _backgroundTaskManager.GetTaskResult(requestId);

			return Ok(taskResult);
		}

		/// <summary>
		/// Accepts a file (PDF) and extracts event details from it.
		/// </summary>
		/// <param name="ticketFile">The uploaded ticket file (PDF).</param>
		/// <returns>Extracted event details (Name, Date/Time, Place).</returns>
		[HttpGet("test")]
		public async Task<IActionResult> EnqueueTask()
		{
			var guid = await _backgroundTaskQueue.EnqueueTask(async (scope, token) =>
			{
				await Task.Delay(500);
				var result = new
				{
					Id = Guid.NewGuid(),
					Data = "Hello"
				};

				return result;
			});

			await _webhookRegistry.SetWebhook(guid, "https://localhost:7143/tickets/webhook");

			return Accepted(guid);
		}

		/// <summary>
		/// Accepts a file (PDF) and extracts event details from it.
		/// </summary>
		/// <param name="ticketFile">The uploaded ticket file (PDF).</param>
		/// <returns>Extracted event details (Name, Date/Time, Place).</returns>
		[HttpPost("webhook")]
		public async Task<IActionResult> WebhookResult(FailedTaskResult res)
		{

			return Accepted(res);
		}
	}
}
