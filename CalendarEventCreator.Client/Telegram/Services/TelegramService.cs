using CalendarEventCreator.Client.Telegram.Handlers.Abstractions;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Services
{
	public class TelegramService
	{
		private readonly ITelegramBotClient _telegramClient;
		private readonly IServiceScopeFactory _scopeFactory;

		public TelegramService(ITelegramBotClientFactory telegramClient, IServiceScopeFactory factory)
		{
			_telegramClient = telegramClient.TelegramBotClient;
			_scopeFactory = factory;
		}

		public async Task StartAsync()
		{
			_telegramClient.StartReceiving(
				updateHandler: HandleUpdateAsync,
				errorHandler: HandleErrorAsync
			);
		}

		private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
		{
			await using var scope = _scopeFactory.CreateAsyncScope();

			var handlers = scope.ServiceProvider.GetServices<IBotHandler>()
				.OrderBy(h => h.Priority);

			var handler = handlers.FirstOrDefault(handler => handler.CanHandle(update));
			if (handler != null)
			{
				await handler.HandleAsync(update);
			}
		}

		private Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
		{
			Console.WriteLine($"Error: {exception.Message}");
			return Task.CompletedTask;
		}
	}
}
