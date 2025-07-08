using CalendarEventCreator.Client.Application.EventService;
using CalendarEventCreator.Client.Domain.Services;
using CalendarEventCreator.Client.Telegram.Handlers.Abstractions;
using CalendarEventCreator.Client.Telegram.Services;
using Shared.BackgroundProcessing;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Handlers.DocUpload
{
	public class DocumentUploadHandler(
		ITelegramBotDocumentService _telegramDocumentService,
		ITelegramMessageSender _sender,
		IBackgroundTaskQueue _taskQueue) : BaseBotHandler
	{
		public override bool CanHandle(Update update)
		{
			return update.Message.Document is not null;
		}

		protected override async Task HandleInternalAsync(Update update)
		{
			var fileDetails = await _telegramDocumentService.GetFileDetails(update.Message.Document);
			var userId = update.Message.Chat.Id;

			await _taskQueue.EnqueueTask(async (scope, token) =>
			{
				var eventService = scope.ServiceProvider.GetRequiredService<IEventService>();
				var eventManager = scope.ServiceProvider.GetRequiredService<IEventManager>();

				var createdEventResult = await eventService.CreateEventFromAttachment(userId, fileDetails, token);
				if (createdEventResult.IsSuccess)
				{
					await eventManager.SaveEvent(createdEventResult.Success);
				}
				else
				{
					var message = Messages.FailedToCreateEventDetails();
					await _sender.SendAsync(update.Message.Chat.Id, message);
				}
			});

			var message = Messages.TicketsFileAccepted();
			await _sender.SendAsync(update.Message.Chat.Id, message);
		}
	}
}
