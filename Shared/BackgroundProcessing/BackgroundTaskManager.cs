namespace Shared.BackgroundProcessing
{
	public class BackgroundTaskManager : IBackgroundTaskManager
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

		public void SetProcessingStatus(Guid taskId)
		{
			var taskResult = GetTaskResult(taskId);
			taskResult.Status = TaskStatus.Processing;
		}

		public void SetTaskError(Guid taskId, string error)
		{
			var taskResult = GetTaskResult(taskId);
			taskResult.Error = error;
			taskResult.Status = TaskStatus.Failed;
		}

		public void SetTaskResult(Guid taskId, object result)
		{
			var taskResult = GetTaskResult(taskId);
			taskResult.Result = result;
			taskResult.Status = TaskStatus.Completed;
		}

		public void SubmitTask(Guid taskId)
		{
			var newTaskResult = new TaskResult
			{
				Id = taskId,
				Status = TaskStatus.Submitted
			};

			_tasks[taskId] = newTaskResult;
		}
	}
}
