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

		public static TelegramMessage VoiceMessageAccepted()
		{
			var template = """
				✅ *We have started processing your message\!*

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
			var template = """
				🏷️ *Event name saved\!* ✅  
				Now, please send me the event location 📍\. 
				""";

			return new TelegramMessage(template, ParseMode.None);
		}

		public static TelegramMessage EventNameSaved()
		{
			var template = """
				🏷️ *Event name saved\!* ✅  
				Now, please send me the event location 📍\.  
				""";

			return new TelegramMessage(template, ParseMode.MarkdownV2);
		}

		public static TelegramMessage EventLocationSaved()
		{
			var template = """
				📍 *Event location saved\!* ✅  
				Now, let me know when the event will occur 🗓️🕒\.  

				📝 _Please use the format:_ `DD/MM/YYYY HH:MM`\.  
				""";

			return new TelegramMessage(template, ParseMode.MarkdownV2);
		}

		public static TelegramMessage EventDateTimeSaved()
		{
			var template = """
				🗓️ *Event date and time saved\!* 🕒✨  
				You can also upload an attachment for the event 📎🖼️\.  

				💡 _Want to skip this part?_ Just send an empty message\. 🚀  
				""";

			return new TelegramMessage(template, ParseMode.MarkdownV2);
		}

		public static TelegramMessage EventDetailsFromVoiceMessageSaved()
		{
			var template = """
				✅ *Event details saved\!* 🎉  
				You can also upload an attachment for the event 📎🖼️\.  

				💡 _Want to skip this part?_ Just send an empty message\. 🚀  
				""";

			return new TelegramMessage(template, ParseMode.MarkdownV2);
		}

		public static TelegramMessage FailedToParseVoiceMessage()
		{
			var template = """
				❓🤔 *Oopsie\!* We didn’t quite catch that\.  
				It seems like my robot brain is having a "does not compute" moment\! 🧠💥  

				👉 Try rephrasing your message, and I’ll do my best to help\! 🚀✨
				""";

			return new TelegramMessage(template, ParseMode.MarkdownV2);
		}

		public static TelegramMessage FailedToCreateEventDetails()
		{
			var template = """
					❌ **Error\: Unable to Parse Event Details** ❌

				We couldn't extract the event details from the tickets you provided\.

				Please double check the information and try again\.
				""";

			return new TelegramMessage(template, ParseMode.MarkdownV2);
		}
	}
}
