namespace Shared.BackgroundProcessing.Results
{
	internal class ProcessingTaskResult : TaskResult
	{
		public ProcessingTaskResult(Guid guid) : base(guid)
		{
			Status = TaskStatus.Processing;
		}
	}
}
