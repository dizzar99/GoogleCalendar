using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Shared.BackgroundEvents
{
	public class EventProcessor<T> : BackgroundService
	{
		private readonly EventPublisher<T> _eventPublisher;
		private readonly IServiceScopeFactory _scopeFactory;
		private readonly ILogger<EventProcessor<T>> _logger;

		public EventProcessor(EventPublisher<T> eventPublisher, IServiceScopeFactory serviceScopeFactory, ILogger<EventProcessor<T>> logger)
		{
			_eventPublisher = eventPublisher;
			_scopeFactory = serviceScopeFactory;
			_logger = logger;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					var eventData = await _eventPublisher.DequeueAsync(stoppingToken);

					using var scope = _scopeFactory.CreateScope();
					var observers = scope.ServiceProvider.GetServices<Abstraction.IObserver<T>>();

					foreach (var observer in observers)
					{
						await observer.Handle(eventData);
					}
				}
				catch (Exception ex)
				{
					_logger.LogError("Failed to process TaskResult");
				}
			}
		}
	}
}
