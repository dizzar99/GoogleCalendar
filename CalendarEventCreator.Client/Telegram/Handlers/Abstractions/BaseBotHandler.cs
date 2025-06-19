using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Handlers.Abstractions
{
	public abstract class BaseBotHandler : IBotHandler
	{
		public virtual int Priority => 10;

		public abstract bool CanHandle(Update update);

		public async Task HandleAsync(Update update)
		{
			try
			{
				await BeforeHandle(update);
				await HandleInternalAsync(update);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		protected virtual Task BeforeHandle(Update update)
		{
			return Task.CompletedTask;
		}
		protected abstract Task HandleInternalAsync(Update update);
	}
}
