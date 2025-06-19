using System.Text.Json;
using TicketDetailsExtractor.DTO;
using TicketDetailsExtractor.SemanticKernel;

namespace TicketDetailsExtractor.Services
{
	public class TicketProcessingService(ISemanticKernelService _semanticKernel, ILogger<TicketProcessingService> _logger) : ITicketProcessingService
	{
		public async Task<TicketDetailsDto> ExtractEventDetailsAsync(byte[] ticketFile)
		{
			var extractedText = await ExtractTextFromPdfAsync(ticketFile);

			var prompt = ConstructPrompt(extractedText);

			var response = await SendToSemanticKernelAsync(prompt);

			var ticketDetails = ParseResponse(response);

			return ticketDetails;
		}

		private async Task<string> ExtractTextFromPdfAsync(byte[] ticketFile)
		{
			using var stream = new MemoryStream(ticketFile);
			var pdfText = await PdfContentTextExtractor.ExtractTextAsync(stream);
			return pdfText;
		}

		private string ConstructPrompt(string extractedText)
		{
			return $@"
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

!Important: The output should contain only JSON document without any text before and after it. Do not place any another text except JSON document in the output.

### Task:
Extract the details from the following ticket text: 
---start ticket text---
{extractedText}
---end ticket-text---
";
		}

		private async Task<string> SendToSemanticKernelAsync(string prompt)
		{
			var result = await _semanticKernel.ExtractDetailsFromPromptAsync(prompt);
			return result.ToString();
		}

		private TicketDetailsDto ParseResponse(string response)
		{
			try
			{
				return JsonSerializer.Deserialize<TicketDetailsDto>(response);
			}
			catch (JsonException ex)
			{
				_logger.LogError("LLM Response: {response}", response);
				throw new InvalidOperationException("Failed to parse LLM response.", ex);
			}
		}
	}
}
