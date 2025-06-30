using Microsoft.Extensions.DependencyInjection;

namespace Shared.BackgroundProcessing.BackgroundTasks
{
	public abstract class BaseBackgroundTask
	{
		public Guid Id { get; set; }
		public abstract Task ExecuteAsync(AsyncServiceScope scope, CancellationToken cancellationToken);
	}
}
