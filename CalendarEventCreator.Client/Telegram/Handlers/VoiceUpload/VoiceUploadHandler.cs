using CalendarEventCreator.Client.Application.UseCases;
using CalendarEventCreator.Client.Domain.Entities;
using CalendarEventCreator.Client.Domain.Services;
using CalendarEventCreator.Client.Telegram.Handlers.Abstractions;
using CalendarEventCreator.Client.Telegram.Services;
using Shared.BackgroundProcessing;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Handlers.VoiceUpload
{
	public class VoiceUploadHandler(
		TelegramBotVoiceService _telegramVoiceService,
		IStore<long, CalendarEventBuilder> _eventStore,
		IStore<long, UserState> _userState,
		ITelegramMessageSender _sender,
		IBackgroundTaskQueue _taskQueue) : BaseBotHandler
	{
		public override bool CanHandle(Update update)
		{
			return update.Message.Voice is not null;
		}

		protected override async Task HandleInternalAsync(Update update)
		{
			var voiceMessage = await _telegramVoiceService.GetAudioDetails(update.Message.Voice);
			var userId = update.Message.Chat.Id;

			await _taskQueue.EnqueueTask(async (scope, token) =>
			{
				var getDetailsFromVoiceMessageUseCase = scope.ServiceProvider.GetRequiredService<GetEventDetailsFromVoiceMessageUseCase>();
				var sender = scope.ServiceProvider.GetRequiredService<ITelegramMessageSender>();

				var eventDetails = await getDetailsFromVoiceMessageUseCase.ExtractDetails(voiceMessage, token);
				if (eventDetails.IsSuccess)
				{
					var details = eventDetails.Success;

					var eventBuilder = new CalendarEventBuilder()
						.WithUserId(userId)
						.WithName(details.EventName)
						.WithDateTime(details.EventDateTime)
						.WithLocation(details.EventPlaceName);

					_eventStore.Set(userId, eventBuilder);
					_userState.Set(userId, UserState.AwaitingAttachment);

					var message = Messages.EventDetailsFromVoiceMessageSaved();
					await sender.SendAsync(userId, message);
				}
				else
				{
					var message = Messages.FailedToParseVoiceMessage();
					await sender.SendAsync(userId, message);
				}
			});

			var message = Messages.VoiceMessageAccepted();
			await _sender.SendAsync(update.Message.Chat.Id, message);
		}
	}
}
