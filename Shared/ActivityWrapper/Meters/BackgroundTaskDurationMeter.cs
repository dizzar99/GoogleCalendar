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
				description: "Duration of background tasks in seconds.",
				advice: new InstrumentAdvice<double> { HistogramBucketBoundaries = GetHistogramBoundaries() }
			);

		}


		public void Report(double elapsedSeconds)
		{
			_taskDurationHistogram.Record(elapsedSeconds);
		}

		private double[] GetHistogramBoundaries()
		{
			const double start = 1.5;
			const double step = 0.5;
			const double end = 20;

			var result = new List<double>((int)((end - start + 1) / step));

			for (var current = start; current <= end; current += step)
			{
				result.Add(current);
			}

			return result.ToArray();
		}
	}
}
