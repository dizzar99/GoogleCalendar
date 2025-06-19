using CalendarEventCreator.Client.Application.Models;

namespace CalendarEventCreator.Client.Application.ExternalServiceInterfaces
{
	public interface IFileUploader
	{
		Task<UploadResult> UploadFileAsync(string accessToken, FileDetails file);
	}
}
