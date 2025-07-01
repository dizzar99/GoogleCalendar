
using Microsoft.Extensions.DependencyInjection;
using Shared.BackgroundProcessing.BackgroundTasks;
using Shared.BackgroundProcessing.Results;
using System.Diagnostics;
using System.Threading.Channels;

namespace Shared.BackgroundProcessing
{
	public class BackgroundTaskQueue(IBackgroundTaskManager _taskManager) : IBackgroundTaskQueue
	{
		private readonly Channel<BaseBackgroundTask> _queue = Channel.CreateUnbounded<BaseBackgroundTask>();

		public async Task<Guid> EnqueueTask(Func<AsyncServiceScope, CancellationToken, Task<object>> workItem)
		{
			var taskGuid = Guid.NewGuid();
			var taskItem = new BackgroundTaskWithResult<object>
			{
				Id = taskGuid,
				Task = workItem,
			};

			var submittedResult = new SubmittedTaskResult(taskGuid);
			_taskManager.UpdateStatus(taskGuid, submittedResult);
			await _queue.Writer.WriteAsync(taskItem);

			return taskGuid;
		}

		public async Task<Guid> EnqueueTask(Func<AsyncServiceScope, CancellationToken, Task> workItem)
		{
			var taskGuid = Guid.NewGuid();
			var taskItem = new BackgroundTaskVoid
			{
				Id = taskGuid,
				Task = workItem,
			};

			var submittedResult = new SubmittedTaskResult(taskGuid);
			_taskManager.UpdateStatus(taskGuid, submittedResult);

			await _queue.Writer.WriteAsync(taskItem);

			return taskGuid;
		}

		public async Task<BaseBackgroundTask> DequeueTask(CancellationToken cancellationToken)
		{
			return await _queue.Reader.ReadAsync(cancellationToken);
		}
	}
}
