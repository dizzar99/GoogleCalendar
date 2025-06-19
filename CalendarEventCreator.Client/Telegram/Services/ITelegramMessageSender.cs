namespace CalendarEventCreator.Client.Telegram.Services
{
	public interface ITelegramMessageSender
	{
		Task SendAsync(long userId, TelegramMessage message);
	}
}
