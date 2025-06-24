using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Shared.BackgroundProcessing
{
	public class QueueHostedService : BackgroundService
	{
		private readonly ILogger<QueueHostedService> _logger;
		private readonly IBackgroundTaskQueue _taskQueue;
		private readonly IServiceScopeFactory _scopeFactory;
		private readonly SemaphoreSlim _semaphore;

		public QueueHostedService(IBackgroundTaskQueue taskQueue,
			IServiceScopeFactory scopeFactory,
			ILogger<QueueHostedService> logger)
		{
			_logger = logger;
			_taskQueue = taskQueue;
			_scopeFactory = scopeFactory;
			_semaphore = new SemaphoreSlim(2);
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

		private async Task ProcessTaskAsync(BackgroundTask task, CancellationToken cancellationToken)
		{
			try
			{
				await _semaphore.WaitAsync(cancellationToken);

				await using var scope = _scopeFactory.CreateAsyncScope();
				var processor = scope.ServiceProvider.GetRequiredService<IBackgroundTaskProcessor>();
				await processor.Process(task, scope, cancellationToken);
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
