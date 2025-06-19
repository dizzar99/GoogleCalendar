
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Channels;

namespace Shared.BackgroundProcessing
{
	public class BackgroundTaskQueue(IBackgroundTaskManager _taskManager) : IBackgroundTaskQueue
	{
		private readonly Channel<BackgroundTask> _queue = Channel.CreateUnbounded<BackgroundTask>();

		public async Task<Guid> EnqueueTask(Func<AsyncServiceScope, CancellationToken, Task<object>> workItem)
		{
			var taskGuid = Guid.NewGuid();
			var taskItem = new BackgroundTask
			{
				Id = taskGuid,
				Task = workItem,
			};

			_taskManager.SubmitTask(taskGuid);
			await _queue.Writer.WriteAsync(taskItem);

			return taskGuid;
		}

		public async Task<BackgroundTask> DequeueTask(CancellationToken cancellationToken)
		{
			return await _queue.Reader.ReadAsync(cancellationToken);
		}
	}
}
