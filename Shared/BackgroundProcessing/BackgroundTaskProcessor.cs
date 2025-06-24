using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Shared.BackgroundProcessing
{
	internal class BackgroundTaskProcessor(IBackgroundTaskManager _taskManager, ILogger<BackgroundTaskProcessor> _logger) : IBackgroundTaskProcessor
	{
		public async Task Process(BackgroundTask task, AsyncServiceScope scope, CancellationToken cancellationToken)
		{
			_logger.LogInformation("Starting processing background task with ID:{taskId}", task.Id);
			var stopwatch = Stopwatch.StartNew();

			try
			{
				_taskManager.SetProcessingStatus(task.Id);
				var result = await task.Task(scope, cancellationToken);
				_logger.LogInformation("Processing of background task ID:{taskId} completed successfully.", task.Id);
				_taskManager.SetTaskResult(task.Id, result);
			}
			catch (Exception ex)
			{
				_logger.LogError("Background task ID:{taskId} failed. ExceptionMessage: {message}", task.Id, ex.Message);
				_taskManager.SetTaskError(task.Id, ex.Message);
			}
			finally
			{
				stopwatch.Stop();
				_logger.LogInformation("Processing of background task ID:{taskId} took:{elapsedSeconds} seconds.", task.Id, stopwatch.Elapsed.TotalSeconds);
			}
		}
	}
}
