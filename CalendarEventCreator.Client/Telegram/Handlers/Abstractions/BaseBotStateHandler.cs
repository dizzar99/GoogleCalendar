using CalendarEventCreator.Client.Domain.Services;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Handlers.Abstractions
{
	public abstract class BaseBotStateHandler : BaseBotHandler
	{
		protected readonly IStore<long, UserState> _userState;

		public BaseBotStateHandler(IStore<long, UserState> contextState)
		{
			_userState = contextState;
		}

		public override bool CanHandle(Update update)
		{
			var chatId = update.Message?.Chat?.Id;

			if (chatId is null) return false;

			var currentUserState = _userState.Get(chatId.Value);
			return currentUserState == State;
		}

		protected abstract UserState State { get; }
	}
}
