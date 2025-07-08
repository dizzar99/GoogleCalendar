//using Azure.AI.Inference;
using Microsoft.Extensions.AI;
using System.Text.Json;
using TicketDetailsExtractor.DTO;
using TicketDetailsExtractor.ExternalServices;

namespace TicketDetailsExtractor.AiService
{
	public class AudioService(IChatClient _client, VoiceConverterService _voiceConverter)
	{
		public async Task<TicketDetailsDto> ExtractDetailsFromAudio(BinaryData binaryData)
		{
			var extractedText = await GetTextFromAudioMessage(binaryData.ToArray());
			var systemMessage = GetSystemMessage();

			var messages = new List<ChatMessage>
			{
				new ChatMessage(ChatRole.System, systemMessage),
				new ChatMessage(ChatRole.User, extractedText)
			};

			var response = await _client.GetResponseAsync(messages);

			return ParseResponse(response.Text);
		}

		private TicketDetailsDto ParseResponse(string response)
		{
			try
			{
				return JsonSerializer.Deserialize<TicketDetailsDto>(response);
			}
			catch (JsonException ex)
			{
				throw new InvalidOperationException("Failed to parse LLM response.", ex);
			}
		}

		private async Task<string> GetTextFromAudioMessage(byte[] data)
		{
			var uploadedAudioUrl = await _voiceConverter.UploadFile(data);
			var transcriptId = await _voiceConverter.SubmitTranscriptRequest(uploadedAudioUrl);
			var result = await _voiceConverter.GetTranscriptText(transcriptId);

			return result;
		}

		private string GetSystemMessage()
		{
			var systemMessage = """
					You are an AI assistant tasked with extracting specific details about an event from a user-provided text. The details you need to extract are:

				1. EventName: The name or title of the event.
				2. EventDateTime: The date and time of the event.
				3. EventLocation: The location where the event will take place.
				4. EventDescription: A brief description of the event.

				The input text will be a transcription of a user's voice message where they describe the event. Your task is to analyze the text and extract the required details. If any detail is missing or unclear, return `null` for that field.

				You must return the results in the following JSON format only:

				```json
				{
				    "EventName": "string or null",
				    "EventDateTime": "string or null",
				    "EventLocation": "string or null",
				    "EventDescription": "string or null"
				}

				Rules:
				Do not include any additional text, explanations, or comments outside the JSON output.
				Ensure the JSON is properly formatted and valid.
				If the input text contains multiple possible events, focus on the first event mentioned.

				Example Input:
				"Создай событие на завтра в 3 часа дня Театр в молодежном театре"

				Example Output:
				{
				    "EventName": "Театр",
				    "EventDateTime": "Friday at 3 PM",
				    "EventLocation": "Молодежный театр",
				    "EventDescription": null
				}

				Output must contain only valid JSON document wihtout any additional text before and after it.

				Important note: if it is not clear what exactly name should be for an event, then you can suggest a generic name based on an event place.

				Example input:
				"Молодежный театр 12/12//2025 в 15:00"

				Example Output:
				Example Output:
				{
				    "EventName": "Театр",
				    "EventDateTime": "12/12//2025 15:00",
				    "EventLocation": "Молодежный театр",
				    "EventDescription": null
				}
				""";

			return systemMessage;
		}
	}
}
