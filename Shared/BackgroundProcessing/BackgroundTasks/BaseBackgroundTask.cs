using Microsoft.Extensions.DependencyInjection;
using Shared.ActivityWrapper;

namespace Shared.BackgroundProcessing.BackgroundTasks
{
	public abstract class BaseBackgroundTask : ActivityContextWrapper
	{
		public Guid Id { get; set; }
		public abstract Task ExecuteAsync(AsyncServiceScope scope, CancellationToken cancellationToken);
	}
}
