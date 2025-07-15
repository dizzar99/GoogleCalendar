using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Shared.ActivityWrapper.Meters;
using System.Diagnostics;

namespace Shared.ActivityWrapper
{
	public static class ActivitySourceDiExtensions
	{
		public static OpenTelemetryBuilder AddActivitySourceServices(this IServiceCollection services, IConfiguration configuration)
		{
			var builder = services.AddActivitySourceServices(configuration, opts => { });
			return builder;
		}

		public static OpenTelemetryBuilder AddActivitySourceServices(this IServiceCollection services, IConfiguration configuration, Action<ActivityOptions> optionsBuilder)
		{
			var activityOptions = new ActivityOptions();
			optionsBuilder(activityOptions);

			var incomingExcludedPaths = GetIncomingExcludedPaths(activityOptions);
			var httpClientExcludedPaths = activityOptions.HttpClientExcludedPaths;
			var options = configuration.GetRequiredSection("ActivityConfig").Get<ActivitySourceOptions>();

			services.AddSingleton<BackgroundTaskDurationMeter>();
			services.AddSingleton<BackgroundTaskCountMeter>();

			services.AddSingleton(provider =>
			{
				return new ActivitySource(options.SourceName);
			});

			services.AddSingleton<ActivityHelper>();

			var builder = services.AddOpenTelemetry()
				.WithTracing(builder =>
				{
					builder
						.AddAspNetCoreInstrumentation(options =>
						{
							options.Filter = context =>
							{
								return !incomingExcludedPaths.Any(path => context.Request.Path.Value.Contains(path));
							};
						})
						.AddHttpClientInstrumentation(opts =>
						{
							opts.FilterHttpRequestMessage = request =>
							{
								return !httpClientExcludedPaths.Any(path => request.RequestUri.AbsoluteUri.Contains(path));
							};
						})
						.AddSource(options.SourceName)
						.SetResourceBuilder(ResourceBuilder.CreateDefault()
							.AddService(options.ServiceName))
						.AddOtlpExporter(opts =>
						{
							opts.Endpoint = new Uri(options.OtlpExporterUrl);
						});
				});

			return builder;
		}

		public static void AddAspMetrics(this OpenTelemetryBuilder otlpBuilder)
		{
			otlpBuilder.WithMetrics(builder =>
			 {
				 builder
					 .AddHttpClientInstrumentation()
					 .AddHttpClientInstrumentation()
					 .AddPrometheusExporter();

				 builder.AddMeter(
					"Microsoft.AspNetCore.Hosting",
					"Microsoft.AspNetCore.Server.Kestrel");

				 builder.AddMeter(BackgroundTaskCountMeter.BackgroundTaskCountMeterName);
				 builder.AddMeter(BackgroundTaskDurationMeter.BackgroundTaskDurationMeterName);

				 builder.AddView("http.server.request.duration",
					new ExplicitBucketHistogramConfiguration
					{
						Boundaries = new double[] { 0, 0.005, 0.01, 0.025, 0.05,
							   0.075, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10 }
					});

			 });
		}

		private static IEnumerable<string> GetIncomingExcludedPaths(ActivityOptions activityOptions)
		{
			List<string> defaultExcludedPaths = ["favicon.ico", "getScriptTag", "/metrics"];
			return defaultExcludedPaths.Concat(activityOptions.AspNetExcludedPaths);
		}
	}
}
