using CalendarEventCreator.Client.Domain.Entities;
using CalendarEventCreator.Client.Domain.Services;
using CalendarEventCreator.Client.Telegram.Handlers.Abstractions;
using CalendarEventCreator.Client.Telegram.Services;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Handlers.Commands
{
	public class CreateEventCommandHandler : BaseBotCommandHandler
	{
		private readonly IStore<long, CalendarEventBuilder> _eventStore;
		private readonly ITelegramMessageSender _sender;
		public CreateEventCommandHandler(ITelegramMessageSender sender, IStore<long, CalendarEventBuilder> eventStore, IStore<long, UserState> state) : base(state)
		{
			_eventStore = eventStore;
			_sender = sender;
		}

		protected override string Command => "create";

		protected override async Task HandleInternalAsync(Update update)
		{
			var userId = update.Message!.Chat.Id;

			var eventBuilder = new CalendarEventBuilder();
			eventBuilder.WithUserId(userId);
			_eventStore.Set(userId, eventBuilder);

			_userState.Set(userId, UserState.AwaitingEventName);

			var message = Messages.StartEventCreation();
			await _sender.SendAsync(userId, message);
		}
	}
}
