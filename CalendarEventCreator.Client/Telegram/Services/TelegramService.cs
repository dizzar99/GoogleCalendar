using CalendarEventCreator.Client.Telegram.Handlers.Abstractions;
using System.Diagnostics;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Services
{
	public class TelegramService
	{
		private readonly ITelegramBotClient _telegramClient;
		private readonly IServiceScopeFactory _scopeFactory;
		private readonly ActivitySource _activitySource;
		private readonly ILogger<TelegramService> _logger;

		public TelegramService(ITelegramBotClientFactory telegramClient, IServiceScopeFactory factory, ActivitySource activitySource, ILogger<TelegramService> logger)
		{
			_telegramClient = telegramClient.TelegramBotClient;
			_scopeFactory = factory;
			_activitySource = activitySource;
			_logger = logger;
		}

		public async Task StartAsync()
		{
			_telegramClient.StartReceiving(
				updateHandler: HandleUpdateAsync,
				errorHandler: HandleErrorAsync
			);

			_logger.LogInformation("Telegram services started listening for updates.");
		}

		private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
		{
			using var activity = CreateActivity(update);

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
			_logger.LogError($"Error: {exception.Message}");
			return Task.CompletedTask;
		}

		private Activity CreateActivity(Update update)
		{
			var activity = _activitySource.StartActivity("Telegram Message Handler", ActivityKind.Server);

			activity?.SetTag("userId", update.Message.Chat.Id);
			activity?.SetTag("userName", update.Message.Chat.FirstName);

			return activity;
		}
	}
}
