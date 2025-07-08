using Microsoft.Extensions.AI;
using System.Diagnostics;

namespace TicketDetailsExtractor.AiService
{
	public class VoiceMessageAiChatService : AiChatService
	{
		public const string ServiceKey = nameof(VoiceMessageAiChatService);
		public VoiceMessageAiChatService(IChatClient client, ILogger<AiChatService> logger, ActivitySource activitySource) : base(client, logger, activitySource)
		{ }

		protected override IEnumerable<string> GetSystemMessage()
		{
			var systemMessage = """
				You are an AI assistant tasked with extracting specific details about an event from a user-provided text. The details you need to extract are:

				1. EventName: The name or title of the event.
				2. EventDateTime: The date and time of the event.
				3. EventLocation: The location where the event will take place.
				4. EventDescription: A brief description of the event.

				The input text will be a transcription of a user's voice message where they describe the event. Your task is to analyze the text and extract the required details. If any detail is missing or unclear, return `null` for that field.

				You must return the results in the following JSON format only:

				{
				    "EventName": "string or null",
				    "EventDateTime": "Date and time in ISO 8601 format",
				    "EventLocation": "string or null",
				    "EventDescription": "string or null"
				}

				For EventDateTime property you should convert date to ISO 8601 format. If a year is not explicetly specified then consider to use a current year.
				Rules:
				Do not include any additional text, explanations, or comments outside the JSON output.
				Ensure the JSON is properly formatted and valid.
				If the input text contains multiple possible events, focus on the first event mentioned.

				Example Input:
				"Создай событие на завтра в 3 часа дня Театр в молодежном театре"

				Example Output:
				{
				    "EventName": "Театр",
				    "EventDateTime": "2025-07-15T00:00:00",
				    "EventLocation": "Молодежный театр",
				    "EventDescription": null
				}

				Important note: if it is not clear what exactly name should be for an event, then you can suggest a generic name based on an event place.

				Example input:
				"Молодежный театр 12/12//2025 в 15:00"

				Example Output:
				{
				    "EventName": "Театр",
				    "EventDateTime": "2025-12-12T15:00:00",
				    "EventLocation": "Молодежный театр",
				    "EventDescription": null
				}

				!IMPORTANT! Output must contain only valid JSON document wihtout any additional text before and after it, which can be sent via REST as JSON document.
				Do not include a format of a response into the response. For example:

				Valid Output:
				"
				{
				    "EventName": "Театр",
				    "EventDateTime": "2025-12-12T15:00:00",
				    "EventLocation": "Молодежный театр",
				    "EventDescription": null
				}
				"

				Invalid Output:
				"
				```json
				{
				    "EventName": "Театр",
				    "EventDateTime": "2025-12-12T15:00:00",
				    "EventLocation": "Молодежный театр",
				    "EventDescription": null
				}
				```
				"
				""";

			yield return systemMessage;

			var currentDateMessage = $"""
				You should use a current date when dealing with non absolute dates.
				Current date in UTC format is: {DateTime.UtcNow}. 
				""";

			yield return currentDateMessage;
		}
	}
}
