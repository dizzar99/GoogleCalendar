using Microsoft.Extensions.Options;
using Telegram.Bot;

namespace CalendarEventCreator.Client.Telegram
{
	public class TelegramBotClientFactory : ITelegramBotClientFactory
	{
		private readonly TelegramBotClient _botClient;

		public TelegramBotClientFactory(IOptions<TelegramConfig> config)
		{
			_botClient = new TelegramBotClient(config.Value.ApiKey);
		}

		public ITelegramBotClient TelegramBotClient => _botClient;
	}
}
