using CalendarEventCreator.Client.Domain.Entities;
using CalendarEventCreator.Client.Domain.Services;
using CalendarEventCreator.Client.Telegram.Handlers.Abstractions;
using CalendarEventCreator.Client.Telegram.Services;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Handlers.StateHandlers
{
	public class EventDescriptionMessageHandler : BaseBotStateHandler
	{
		private readonly IStore<long, CalendarEventBuilder> _eventStore;
		private readonly ITelegramMessageSender _sender;

		public EventDescriptionMessageHandler(ITelegramMessageSender sender, IStore<long, CalendarEventBuilder> eventStore, IStore<long, UserState> userStateStore) : base(userStateStore)
		{
			_eventStore = eventStore;
			_sender = sender;
		}

		protected override UserState State => UserState.AwaitingEventLocation;

		protected override async Task HandleInternalAsync(Update update)
		{
			var userId = update.Message!.Chat.Id;

			var message = update.Message.Text;
			if (message is not null)
			{
				var eventBuilder = _eventStore.Get(userId);
				eventBuilder.WithName(update.Message!.Text!);
				_eventStore.Set(userId, eventBuilder);
			}

			_userState.Set(userId, UserState.AwaitingEventDate);

			var response = Messages.EventLocationSaved();
			await _sender.SendAsync(userId, response);
		}
	}
}
