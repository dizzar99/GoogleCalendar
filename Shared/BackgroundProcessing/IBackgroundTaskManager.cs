namespace Shared.BackgroundProcessing
{
	public interface IBackgroundTaskManager
	{
		TaskResult GetTaskResult(Guid taskId);
		void SetTaskResult(Guid taskId, object result);
		void SetTaskError(Guid taskId, string error);
		void SetProcessingStatus(Guid taskId);
		void SubmitTask(Guid taskId);
	}
}
