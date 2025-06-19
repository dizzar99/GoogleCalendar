using Telegram.Bot;

namespace CalendarEventCreator.Client.Telegram.Services
{
	public class MessageSender : ITelegramMessageSender
	{
		private readonly ITelegramBotClient _botClient;

		public MessageSender(ITelegramBotClientFactory telegramBotPersistentClient)
		{
			_botClient = telegramBotPersistentClient.TelegramBotClient;
		}

		public async Task SendAsync(long userId, TelegramMessage notification)
		{
			await _botClient.SendMessage(chatId: userId, text: notification.Content, parseMode: notification.ParseMode);
		}
	}
}
