namespace Shared.ActivityWrapper
{
	public class ActivityOptions
	{
		public IEnumerable<string> AspNetExcludedPaths { get; set; } = new List<string>();
		public IEnumerable<string> HttpClientExcludedPaths { get; set; } = new List<string>();
	}
}
