using Microsoft.Extensions.DependencyInjection;
using Shared.BackgroundProcessing.BackgroundTasks;

namespace Shared.BackgroundProcessing
{
	public interface IBackgroundTaskQueue
	{
		Task<Guid> EnqueueTask(Func<AsyncServiceScope, CancellationToken, Task<object>> workItem);
		Task<Guid> EnqueueTask(Func<AsyncServiceScope, CancellationToken, Task> workItem);
		Task<BaseBackgroundTask> DequeueTask(CancellationToken cancellationToken);
	}
}
