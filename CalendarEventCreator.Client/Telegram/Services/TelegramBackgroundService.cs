namespace CalendarEventCreator.Client.Telegram.Services
{
	public class TelegramBackgroundService(TelegramService _telegramService) : BackgroundService
	{
		protected override Task ExecuteAsync(CancellationToken stoppingToken)
		{
			return _telegramService.StartAsync();
		}
	}
}
