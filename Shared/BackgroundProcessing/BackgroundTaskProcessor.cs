using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.ActivityWrapper;
using Shared.ActivityWrapper.Meters;
using Shared.BackgroundProcessing.BackgroundTasks;
using Shared.BackgroundProcessing.Results;
using System.Diagnostics;

namespace Shared.BackgroundProcessing
{
	internal class BackgroundTaskProcessor(IBackgroundTaskManager _taskManager, 
		ILogger<BackgroundTaskProcessor> _logger,
		BackgroundTaskDurationMeter _taskDurationMeter,
		BackgroundTaskCountMeter _taskCountMeter,
		ActivityHelper _activityHelper) : IBackgroundTaskProcessor
	{
		public async Task<TaskResult> Process(BaseBackgroundTask task, AsyncServiceScope scope, CancellationToken cancellationToken)
		{
			using var activity = StartBackgroundActivity(task);

			_taskCountMeter.Inc();

			_logger.LogInformation("Starting processing background task with ID:{taskId}", task.Id);
			var stopwatch = Stopwatch.StartNew();

			TaskResult taskResult;
			try
			{
				var processingStatus = new ProcessingTaskResult(task.Id);
				_taskManager.UpdateStatus(task.Id, processingStatus);

				await task.ExecuteAsync(scope, cancellationToken);

				if (task is BackgroundTaskWithResult<object> taskWithResult)
				{
					taskResult = new CompletedTaskResult<object>(task.Id, taskWithResult.Result);
				}
				else
				{
					taskResult = new CompletedTaskResult(task.Id);
				}

				_logger.LogInformation("Processing of background task ID:{taskId} completed successfully.", task.Id);
				_taskManager.UpdateStatus(task.Id, taskResult);
			}
			catch (Exception ex)
			{
				_logger.LogError("Background task ID:{taskId} failed. ExceptionMessage: {message}", task.Id, ex.Message);
				taskResult = new FailedTaskResult(task.Id, ex.Message);
				_taskManager.UpdateStatus(task.Id, taskResult);
			}
			finally
			{
				stopwatch.Stop();
				_taskCountMeter.Dec();
				_taskDurationMeter.Report(stopwatch.Elapsed.TotalSeconds);
			}

			return taskResult;
		}

		private Activity StartBackgroundActivity(ActivityContextWrapper activityContext)
		{
			var activity = _activityHelper.StartActivity("Start background processing", activityContext);

			if (activity != null)
			{
				activity.SetTag("messaging.system", "background_task");
			}

			return activity;
		}
	}
}
