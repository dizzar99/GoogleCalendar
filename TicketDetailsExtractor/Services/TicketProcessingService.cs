using TicketDetailsExtractor.AiService;
using TicketDetailsExtractor.DTO;
using TicketDetailsExtractor.ExternalServices;

namespace TicketDetailsExtractor.Services
{
	public class TicketProcessingService : ITicketProcessingService
	{
		private readonly IAiChatService _chatService;
		private readonly ILogger<TicketProcessingService> _logger;
		public TicketProcessingService(IServiceProvider provider, ILogger<TicketProcessingService> logger)
		{
			_chatService = provider.GetRequiredKeyedService<IAiChatService>(TicketAiChatService.ServiceKey);
			_logger = logger;
		}

		public async Task<TicketDetailsDto> ExtractEventDetailsAsync(byte[] ticketFile)
		{
			var extractedText = await ExtractTextFromPdfAsync(ticketFile);
			var response = await GenerateAiResponse(extractedText);

			return response;
		}

		private async Task<string> ExtractTextFromPdfAsync(byte[] ticketFile)
		{
			using var stream = new MemoryStream(ticketFile);
			var pdfText = await PdfContentTextExtractor.ExtractTextAsync(stream);
			return pdfText;
		}

		private async Task<TicketDetailsDto> GenerateAiResponse(string prompt)
		{
			var result = await _chatService.GetLLMResponse<TicketDetailsDto>(prompt);
			return result;
		}

		//private TicketDetailsDto ParseResponse(string response)
		//{
		//	try
		//	{
		//		return JsonSerializer.Deserialize<TicketDetailsDto>(response);
		//	}
		//	catch (JsonException ex)
		//	{
		//		_logger.LogError("LLM Response: {response}", response);
		//		throw new InvalidOperationException("Failed to parse LLM response.", ex);
		//	}
		//}
	}
}
