using CalendarEventCreator.Client.Domain.Services;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Handlers.Abstractions
{
	public abstract class BaseBotCommandHandler : BaseBotHandler
	{
		private const string CommandPrefix = "/";
		protected readonly IStore<long, UserState> _userState;

		protected BaseBotCommandHandler(IStore<long, UserState> state)
		{
			_userState = state;
		}

		public override bool CanHandle(Update update)
		{
			var command = update.Message?.Text;

			return command?.StartsWith($"{CommandPrefix}{Command}") ?? false;
		}

		protected override Task BeforeHandle(Update update)
		{
			var userId = update.Message?.Chat?.Id;
			if (userId is not null)
			{
				_userState.Set(userId ?? 0, UserState.None);
			}

			return Task.CompletedTask;
		}

		public override int Priority => 1;

		protected abstract string Command { get; }
	}
}
