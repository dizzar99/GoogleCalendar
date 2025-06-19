using Microsoft.Extensions.DependencyInjection;

namespace Shared.BackgroundProcessing
{
	public interface IBackgroundTaskQueue
	{
		Task<Guid> EnqueueTask(Func<AsyncServiceScope, CancellationToken, Task<object>> workItem);
		Task<BackgroundTask> DequeueTask(CancellationToken cancellationToken);
	}
}
