using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.BackgroundProcessing.BackgroundTasks
{
	internal class BackgroundTaskVoid : BaseBackgroundTask
	{
		public Func<AsyncServiceScope, CancellationToken, Task> Task { get; set; }
		public override Task ExecuteAsync(AsyncServiceScope scope, CancellationToken cancellationToken)
		{
			return Task(scope, cancellationToken);
		}
	}
}
