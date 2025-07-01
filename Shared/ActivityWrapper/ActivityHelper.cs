using OpenTelemetry.Context.Propagation;
using System.Diagnostics;

namespace Shared.ActivityWrapper
{
	public class ActivityHelper(ActivitySource _activitySource)
	{
		public Activity StartActivity(string name, ActivityContextWrapper context)
		{
			var propagator = Propagators.DefaultTextMapPropagator;
			var parentContext = propagator.Extract(default, context.ActivityContext, (headers, key) =>
			{
				if (headers.TryGetValue(key, out var value) && value is string)
				{
					return [value.ToString()];
				}
				return Enumerable.Empty<string>();	
			});

			var activity = _activitySource.StartActivity(
				name,
				ActivityKind.Internal,
				parentContext.ActivityContext);

			return activity;
		}
	}
}
