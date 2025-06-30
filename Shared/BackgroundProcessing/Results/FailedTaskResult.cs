namespace Shared.BackgroundProcessing.Results
{
	public class FailedTaskResult : TaskResult
	{
		public string Error { get; set; }

		public FailedTaskResult(Guid guid, string message) : base(guid)
		{
			Status = TaskStatus.Failed;
			Error = message;
		}
	}
}
