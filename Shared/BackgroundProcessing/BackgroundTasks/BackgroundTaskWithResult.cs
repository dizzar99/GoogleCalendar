using Microsoft.Extensions.DependencyInjection;

namespace Shared.BackgroundProcessing.BackgroundTasks
{
	internal class BackgroundTaskWithResult<T> : BaseBackgroundTask
	{
		public required Func<AsyncServiceScope, CancellationToken, Task<T>> Task { get; set; }
		public T Result { get; private set; }

		public override async Task ExecuteAsync(AsyncServiceScope scope, CancellationToken cancellationToken)
		{
			var result = await Task(scope, cancellationToken);
			Result = result;
		}
	}
}
