namespace CalendarEventCreator.Client.Application.Models
{
	public class FileDetails
	{
		public byte[] File { get; set; }
		public string FileName { get; set; }

		public string MimeType { get; set; } = "application/pdf";
	}
}
