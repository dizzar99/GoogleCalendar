using Microsoft.Extensions.DependencyInjection;

namespace Shared.BackgroundProcessing
{
	public class BackgroundTask
	{
		public Guid Id { get; set; }
		public required Func<AsyncServiceScope, CancellationToken, Task<object>> Task { get; set; }
	}
}
