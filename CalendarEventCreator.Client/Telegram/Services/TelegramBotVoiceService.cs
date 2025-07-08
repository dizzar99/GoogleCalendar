using Telegram.Bot;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Services
{
	public class TelegramBotVoiceService
	{
		private readonly ITelegramBotClient _telegramBotClient;

		public TelegramBotVoiceService(ITelegramBotClientFactory botFactory)
		{
			_telegramBotClient = botFactory.TelegramBotClient;
		}

		public async Task<byte[]> GetAudioDetails(Voice voice)
		{
			using var stream = new MemoryStream();
			var file = await _telegramBotClient.GetInfoAndDownloadFile(voice.FileId, stream);

			return stream.ToArray();
		}
	}
}
