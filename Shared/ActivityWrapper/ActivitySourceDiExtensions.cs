using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Diagnostics;

namespace Shared.ActivityWrapper
{
	public static class ActivitySourceDiExtensions
	{
		public static IServiceCollection AddActivitySourceServices(this IServiceCollection services, IConfiguration configuration)
		{
			var options = configuration.GetRequiredSection("ActivityConfig").Get<ActivitySourceOptions>();

			services.AddSingleton(provider =>
			{
				return new ActivitySource(options.SourceName);
			});

			services.AddSingleton<ActivityHelper>();

			services.AddOpenTelemetry()
				.WithTracing(builder =>
				{
					builder
						.AddAspNetCoreInstrumentation(options =>
						{
							var excludedPaths = new List<string>
							{
								"favicon.ico",
								"getScriptTag"
							};

							options.Filter = context =>
							{
								return !excludedPaths.Any(path => context.Request.Path.Value.Contains(path));
							};
						})
						.AddHttpClientInstrumentation()
						.AddSource(options.SourceName)
						.SetResourceBuilder(ResourceBuilder.CreateDefault()
							.AddService(options.ServiceName))
						.AddConsoleExporter();
				});

			return services;
		}
	}
}
