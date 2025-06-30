using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.BackgroundEvents.Abstraction;
using Shared.BackgroundProcessing.BackgroundTasks;
using Shared.BackgroundProcessing.Results;

namespace Shared.BackgroundProcessing
{
	public class QueueHostedService : BackgroundService
	{
		private readonly ILogger<QueueHostedService> _logger;
		private readonly IBackgroundTaskQueue _taskQueue;
		private readonly IServiceScopeFactory _scopeFactory;
		private readonly SemaphoreSlim _semaphore;
		private readonly ISubject<TaskResult> _eventPublisher;

		public QueueHostedService(IBackgroundTaskQueue taskQueue,
			IServiceScopeFactory scopeFactory,
			ISubject<TaskResult> eventPublisher,
			ILogger<QueueHostedService> logger)
		{
			_logger = logger;
			_taskQueue = taskQueue;
			_scopeFactory = scopeFactory;
			_semaphore = new SemaphoreSlim(200);
			_eventPublisher = eventPublisher;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			_logger.LogInformation("Queue hosted service is running.");

			var activeTasks = new List<Task>();

			while (!stoppingToken.IsCancellationRequested)
			{
				var taskItem = await _taskQueue.DequeueTask(stoppingToken);

				var task = ProcessTaskAsync(taskItem, stoppingToken);
				activeTasks.Add(task);

				CleanupCompletedTasks(activeTasks);
			}

			await Task.WhenAll(activeTasks);
		}

		private async Task ProcessTaskAsync(BaseBackgroundTask task, CancellationToken cancellationToken)
		{
			try
			{
				await _semaphore.WaitAsync(cancellationToken);

				await using var scope = _scopeFactory.CreateAsyncScope();
				var processor = scope.ServiceProvider.GetRequiredService<IBackgroundTaskProcessor>();
				var taskResult = await processor.Process(task, scope, cancellationToken);
				await _eventPublisher.Publish(taskResult);
			}
			finally
			{
				_semaphore.Release();
			}
		}

		private void CleanupCompletedTasks(List<Task> runningTasks)
		{
			runningTasks.RemoveAll(t => t.IsCompleted);
		}
	}
}
