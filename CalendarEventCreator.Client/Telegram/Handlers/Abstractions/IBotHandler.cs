using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Handlers.Abstractions
{
	public interface IBotHandler
	{
		bool CanHandle(Update update);
		Task HandleAsync(Update update);
		int Priority { get; }
	}
}
