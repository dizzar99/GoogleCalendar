using Telegram.Bot.Types.Enums;

namespace CalendarEventCreator.Client.Telegram
{
	public record TelegramMessage(string Content, ParseMode ParseMode);

}
