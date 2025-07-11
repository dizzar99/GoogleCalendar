using System.Diagnostics.Metrics;

namespace Shared.ActivityWrapper.Meters
{
	public class BackgroundTaskCountMeter
	{
		public const string BackgroundTaskCountMeterName = nameof(BackgroundTaskCountMeter);
		private static readonly Meter _meter = new(BackgroundTaskCountMeterName, "1.0.0");

		private static long _activeTaskCount = 0;

		private static readonly ObservableGauge<long> _meterGauge = _meter.CreateObservableGauge<long>("background_tasks_active",
			() => new[] { new Measurement<long>(_activeTaskCount) },
			description: "Number of active background tasks currently running.");

		public void Inc()
		{
			Interlocked.Increment(ref _activeTaskCount);
		}

		public void Dec()
		{
			Interlocked.Decrement(ref _activeTaskCount);
		}
	}
}
