using Shared.BackgroundProcessing.Results;

namespace Shared.BackgroundProcessing
{
	public interface IBackgroundTaskManager
	{
		TaskResult GetTaskResult(Guid taskId);
		void UpdateStatus(Guid taskId, TaskResult result);
	}
}
