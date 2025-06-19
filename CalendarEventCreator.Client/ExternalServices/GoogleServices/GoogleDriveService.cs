using CalendarEventCreator.Client.Application.ExternalServiceInterfaces;
using CalendarEventCreator.Client.Application.Models;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Upload;

namespace CalendarEventCreator.Client.ExternalServices.GoogleServices
{
	public class GoogleDriveService : IFileUploader
	{
		public async Task<UploadResult> UploadFileAsync(string accessToken, FileDetails file)
		{
			var credential = GoogleCredential.FromAccessToken(accessToken);
			var driveService = new DriveService(new BaseClientService.Initializer
			{
				HttpClientInitializer = credential,
				ApplicationName = "GoogleDriveFileUploadService"
			});

			var fileMetadata = new Google.Apis.Drive.v3.Data.File
			{
				Name = file.FileName
			};

			using var stream = new MemoryStream(file.File);
			var request = driveService.Files.Create(fileMetadata, stream, file.MimeType);
			request.Fields = "id";

			var progress = await request.UploadAsync();

			if (progress.Status == UploadStatus.Completed)
			{
				var uploadedFile = request.ResponseBody;

				var url = await GetFileUrl(uploadedFile.Id);

				return new UploadResult
				{
					FileId = uploadedFile.Id,
					Url = url
				};
			}
			else
			{
				return null;
			}
		}

		private async Task<string> GetFileUrl(string fileId)
		{
			string publicUrl = $"https://drive.google.com/file/d/{fileId}/view?usp=sharing";
			return publicUrl;
		}
	}
}
