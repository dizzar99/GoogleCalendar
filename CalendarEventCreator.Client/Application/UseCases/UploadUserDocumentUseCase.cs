using CalendarEventCreator.Client.Application.ExternalServiceInterfaces;
using CalendarEventCreator.Client.Application.Models;
using System.Diagnostics;

namespace CalendarEventCreator.Client.Application.UseCases
{
	public class UploadUserDocumentUseCase(IFileUploader _fileUploader, IAuthorizationClient _authorizationClient, ActivitySource _activitySource)
	{
		public async Task<UploadResult> Process(long userId, FileDetails fileDetails)
		{
			using var activity = _activitySource.StartActivity("Uploading user attachment.");
			activity?.SetTag("user.id", userId);
			activity?.SetTag("file.size", fileDetails.File.Length);

			var accessToken = await _authorizationClient.GetAccessTokenAsync(userId.ToString());
			var uploadResult = await _fileUploader.UploadFileAsync(accessToken, fileDetails);

			return uploadResult;
		}
	}
}
