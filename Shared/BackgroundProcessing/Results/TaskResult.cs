namespace Shared.BackgroundProcessing.Results
{
	public abstract class TaskResult
	{
		public Guid Id { get; set; }
		public TaskStatus Status { get; set; }

		protected TaskResult(Guid guid) => Id = guid;
	}
}
