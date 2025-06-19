using CalendarEventCreator.Client.Application.Models;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Services
{
	public interface ITelegramBotDocumentService
	{
		Task<FileDetails> GetFileDetails(Document document);
	}
}
