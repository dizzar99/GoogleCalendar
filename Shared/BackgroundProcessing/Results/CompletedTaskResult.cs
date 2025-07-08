namespace Shared.BackgroundProcessing.Results
{
	public class CompletedTaskResult : TaskResult
	{
		public CompletedTaskResult(Guid guid) : base(guid) 
		{
			Id = guid;
			Status = TaskStatus.Completed;
		}
	}

	public class CompletedTaskResult<T> : CompletedTaskResult
	{
		public T Result { get; set; }

		public CompletedTaskResult(Guid guid, T result) : base(guid) => Result = result;
	}
}
