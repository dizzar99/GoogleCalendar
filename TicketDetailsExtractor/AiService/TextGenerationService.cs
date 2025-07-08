
using Microsoft.Extensions.AI;

namespace TicketDetailsExtractor.AiService
{
	public class TextGenerationService(IChatClient _client) : IAITextGenerationService
	{
		public async Task<string> ExtractDetailsFromPromptAsync(string prompt)
		{
			var systemMessage = GetSystemMessage();

			var messages = new List<ChatMessage>
			{
				new ChatMessage(ChatRole.System, systemMessage),
				new ChatMessage(ChatRole.User, prompt)
			};

			var response = await _client.GetResponseAsync(messages);

			return response.Text;

		}

		private string GetSystemMessage()
		{
			var systemMessage = $@"
You are an intelligent assistant tasked with extracting specific details from a ticket text. Your goal is to identify and return the following event details in JSON format:

1. **Event Name**: The name of the event (e.g., a play, concert, or exhibition).
2. **Event Date and Time**: The date and time of the event in ISO 8601 format (e.g., YYYY-MM-DDTHH:MM:SS).
3. **Event Place Name**: The name of the venue where the event will take place.
4. **Event Place Address**: The full address of the venue.

The text may include additional information unrelated to the event details (e.g., terms and conditions, ticket policies). Focus only on extracting the required details listed above. The text might also be in a language other than English, but you must still identify the event details correctly.

### Instructions:
- Carefully read the provided ticket text and identify the required details.
- Use the ISO 8601 format for the date and time (e.g., \""2025-06-27T19:00:00\"").
- Return the extracted information **only** in the following JSON format:
  ```json
  {{
      \""EventName\"": \""<Name of the event>\"",
      \""EventDateTime\"": \""<Date and time in ISO 8601 format>\"",
      \""EventPlaceName\"": \""<Name of the place>\"",
      \""EventPlaceAddress\"": \""<Address of the place>\""
  }}

!Important: The output should contain only JSON document without any text before and after it, and without any prefixes as ```json and postfixes. Do not place any another text except JSON document in the output.
The result should only contain a valid JSON document that can be deserialized into object

If it is not possible to extract all necessary details, then provide a json of the specified format that contain empty fields";

			return systemMessage;
		}
	}
}
