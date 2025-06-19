using Microsoft.Extensions.DependencyInjection;

namespace Shared.BackgroundProcessing
{
	internal interface IBackgroundTaskProcessor
	{
		Task Process(BackgroundTask task, AsyncServiceScope scope, CancellationToken token);
	}
}
