using Telegram.Bot.Types.Enums;

namespace CalendarEventCreator.Client.Telegram
{
	public static class Messages
	{
		public static TelegramMessage Authenticate(string url)
		{
			var template = $"""
				🌟 *Welcome to My Awesome Bot\!* 🌟

				To get started, please authenticate with your Google account\.
				👉 [Click here to authenticate]({url})

				🔒 *Why do we need this?*
				\- To help you manage your Google Calendar seamlessly\.
				\- To upload and manage files on Google Drive\.
				Don't worry, your data is safe with us\! ✅
				""";

			return new TelegramMessage(template, ParseMode.MarkdownV2);
		}

		public static TelegramMessage TicketsFileAccepted()
		{
			var template = """
				✅ *File Uploaded Successfully\!*

				Your file has been uploaded and we have started processing it\. 🛠️  
				You will be notified as soon as the processing is complete\. 📢  

				Thank you for your patience\! 🙏
				""";

			return new TelegramMessage(template, ParseMode.MarkdownV2);
		}

		public static TelegramMessage EventCreated(string eventUrl)
		{
			var template = $"""
				🎉 *Event Added to Your Google Calendar\!*

				Your event has been successfully added to your Google Calendar\. 🗓️  
				You can view it by clicking the link below\:

				👉 [View Event]({eventUrl})

				Thank you for using our service\! 🚀
				""";

			return new TelegramMessage(template, ParseMode.MarkdownV2);
		}

		public static TelegramMessage StartEventCreation()
		{
			var template = "What is a name of the event?";

			return new TelegramMessage(template, ParseMode.None);
		}

		public static TelegramMessage EventNameSaved()
		{
			var template = "Event name saved. Please now send me a location.";

			return new TelegramMessage(template, ParseMode.None);
		}

		public static TelegramMessage EventLocationSaved()
		{
			var template = "Event location saved. Please now let me know when the event will occur (DD/MM/YYYY HH:MM)";

			return new TelegramMessage(template, ParseMode.None);
		}

		public static TelegramMessage EventDateTimeSaved()
		{
			var template = "Event date and time saved. You also can upload an attachment for the event... Send and empty message to skip.";

			return new TelegramMessage(template, ParseMode.None);
		}
	}
}
