using CalendarEventCreator.Client.Application.ExternalServiceInterfaces;
using CalendarEventCreator.Client.Application.Models;

namespace CalendarEventCreator.Client.Application.UseCases
{
	public class UploadUserDocumentUseCase
	{
		private readonly IFileUploader _fileUploader;
		private readonly IAuthorizationClient _authorizationClient;

		public UploadUserDocumentUseCase(
			IFileUploader fileUploader,
			IAuthorizationClient authorizationClient)
		{
			_authorizationClient = authorizationClient;
			_fileUploader = fileUploader;
		}

		public async Task<UploadResult> Process(long userId, FileDetails fileDetails)
		{
			var accessToken = await _authorizationClient.GetAccessTokenAsync(userId.ToString());
			var uploadResult = await _fileUploader.UploadFileAsync(accessToken, fileDetails);

			return uploadResult;
		}
	}
}
