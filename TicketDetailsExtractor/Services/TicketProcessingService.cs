using System.Text.Json;
using TicketDetailsExtractor.AiService;
using TicketDetailsExtractor.DTO;

namespace TicketDetailsExtractor.Services
{
	public class TicketProcessingService(IAITextGenerationService _textGenerationService, ILogger<TicketProcessingService> _logger) : ITicketProcessingService
	{
		public async Task<TicketDetailsDto> ExtractEventDetailsAsync(byte[] ticketFile)
		{
			var extractedText = await ExtractTextFromPdfAsync(ticketFile);

			var response = await GenerateAiResponse(extractedText);

			var ticketDetails = ParseResponse(response);

			return ticketDetails;
		}

		private async Task<string> ExtractTextFromPdfAsync(byte[] ticketFile)
		{
			using var stream = new MemoryStream(ticketFile);
			var pdfText = await PdfContentTextExtractor.ExtractTextAsync(stream);
			return pdfText;
		}

		private async Task<string> GenerateAiResponse(string prompt)
		{
			var result = await _textGenerationService.ExtractDetailsFromPromptAsync(prompt);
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
