using Microsoft.Extensions.DependencyInjection;
using Shared.BackgroundProcessing;

namespace Shared
{
	public static class BackgroundTasksDIExtensions
	{
		public static IServiceCollection RegisterBackgroundServices(this IServiceCollection services)
		{
			services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
			services.AddSingleton<IBackgroundTaskManager, BackgroundTaskManager>();
			services.AddTransient<IBackgroundTaskProcessor,  BackgroundTaskProcessor>();

			//services.AddSingleton<TaskProcessorFactory>();
			services.AddHostedService<QueueHostedService>();

			return services;
		}
	}
}
