using Microsoft.Extensions.DependencyInjection;
using Shared.BackgroundEvents.Abstraction;
using Shared.BackgroundEvents;
using Shared.BackgroundProcessing;
using Shared.BackgroundProcessing.Results;

namespace Shared
{
	public static class BackgroundTasksDIExtensions
	{
		public static IServiceCollection RegisterBackgroundServices(this IServiceCollection services)
		{
			services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
			services.AddSingleton<IBackgroundTaskManager, InMemoryBackgroundTaskManager>();
			services.AddTransient<IBackgroundTaskProcessor,  BackgroundTaskProcessor>();

			services.AddSingleton<EventPublisher<TaskResult>>();

			services.AddSingleton<WebhookRegistry>();
			services.AddSingleton<BackgroundEvents.Abstraction.IObserver<TaskResult>, WebhookManager>();
			services.AddSingleton<ISubject<TaskResult>>(sp => sp.GetRequiredService<EventPublisher<TaskResult>>());

			services.AddHostedService<QueueHostedService>();
			services.AddHostedService<EventProcessor<TaskResult>>();

			services.AddHttpClient();

			return services;
		}
	}
}
