using TicketDetailsExtractor.AiService;
using TicketDetailsExtractor.AiService.Factory;
using TicketDetailsExtractor.DTO;
using TicketDetailsExtractor.ExternalServices;

namespace TicketDetailsExtractor.Services
{
	public class TicketProcessingService : ITicketProcessingService
	{
		private readonly IAiChatService _chatService;
		private readonly ILogger<TicketProcessingService> _logger;

		public TicketProcessingService(IAiChatServiceFactory aiChatServiceFactory, ILogger<TicketProcessingService> logger)
		{
			_chatService = aiChatServiceFactory.GetService(AiChatServiceType.TicketDetails);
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
	}
}
