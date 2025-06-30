using Microsoft.Extensions.DependencyInjection;
using Shared.BackgroundProcessing.BackgroundTasks;
using Shared.BackgroundProcessing.Results;

namespace Shared.BackgroundProcessing
{
	internal interface IBackgroundTaskProcessor
	{
		Task<TaskResult> Process(BaseBackgroundTask task, AsyncServiceScope scope, CancellationToken token);
	}
}
