using OpenTelemetry;
using OpenTelemetry.Context.Propagation;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Shared.ActivityWrapper
{
	public class ActivityContextWrapper
	{
		private readonly Dictionary<string, object> activityContext = new();

		public ActivityContextWrapper()
		{
			var propagator = Propagators.DefaultTextMapPropagator;

			propagator.Inject(new PropagationContext(Activity.Current?.Context ?? default, Baggage.Current), activityContext, (headers, key, value) =>
			{
				headers[key] = value;
			});
		}

		public ReadOnlyDictionary<string, object> ActivityContext => activityContext.AsReadOnly();
	}
}
