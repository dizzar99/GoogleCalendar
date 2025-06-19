namespace Shared.BackgroundProcessing
{
	public class TaskResult
	{
		public Guid Id { get; set; }
		public TaskStatus Status { get; set; }
		public object Result { get; set; }
		public string Error { get; set; }
	}
}
