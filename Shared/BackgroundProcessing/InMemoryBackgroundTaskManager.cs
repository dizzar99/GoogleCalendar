using Shared.BackgroundProcessing.Results;

namespace Shared.BackgroundProcessing
{
	public class InMemoryBackgroundTaskManager : IBackgroundTaskManager
	{
		private readonly Dictionary<Guid, TaskResult> _tasks = new Dictionary<Guid, TaskResult>();
		public TaskResult GetTaskResult(Guid taskId)
		{
			if (_tasks.ContainsKey(taskId))
			{
				return _tasks[taskId];
			}

			return null;
		}

		public void UpdateStatus(Guid guid, TaskResult taskResult)
		{
			_tasks[guid] = taskResult;
		}
	}
}
