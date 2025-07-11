using System.Diagnostics.Metrics;

namespace Shared.ActivityWrapper.Meters
{
	public class BackgroundTaskDurationMeter
	{
		public const string BackgroundTaskDurationMeterName = nameof(BackgroundTaskDurationMeter);
		private readonly Meter _meter = new(BackgroundTaskDurationMeterName, "1.0.0");

		private readonly Histogram<double> _taskDurationHistogram;

		public BackgroundTaskDurationMeter()
		{
			_taskDurationHistogram = _meter.CreateHistogram<double>(
				"background_task_duration_seconds",
				unit: "s",
				description: "Duration of background tasks in seconds."
			);
		}

		public void Report(double elapsedSeconds)
		{
			_taskDurationHistogram.Record(elapsedSeconds);
		}
	}
}
