using CalendarEventCreator.Client.Application.Models;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Services
{
	public class TelegramBotDocumentService : ITelegramBotDocumentService
	{
		private readonly ITelegramBotClient _telegramBotClient;

		public TelegramBotDocumentService(ITelegramBotClientFactory botFactory)
		{
			_telegramBotClient = botFactory.TelegramBotClient;
		}

		public async Task<FileDetails> GetFileDetails(Document document)
		{
			using var stream = new MemoryStream();
			var file = await _telegramBotClient.GetInfoAndDownloadFile(document.FileId, stream);

			var fileDetails = new FileDetails
			{
				File = stream.ToArray(),
				FileName = document.FileName
			};

			return fileDetails;
		}
	}
}
