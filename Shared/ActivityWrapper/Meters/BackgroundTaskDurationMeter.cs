using System.Diagnostics.Metrics;

namespace Shared.ActivityWrapper.Meters
{
	public class BackgroundTaskDurationMeter
	{
		public const string BackgroundTaskDurationMeterName = nameof(BackgroundTaskDurationMeter);
		private static readonly Meter _meter = new(BackgroundTaskDurationMeterName, "1.0.0");

		private static readonly Histogram<double> _taskDurationHistogram = _meter.CreateHistogram<double>(
			"background_task_duration_seconds",
			"Duration of background tasks in seconds."
		);

		public void Report(double elapsedSeconds)
		{
			_taskDurationHistogram.Record(elapsedSeconds);
		}
	}
}
