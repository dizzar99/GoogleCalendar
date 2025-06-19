using Telegram.Bot;

namespace CalendarEventCreator.Client.Telegram
{
	public interface ITelegramBotClientFactory
	{
		ITelegramBotClient TelegramBotClient { get; }
	}
}
