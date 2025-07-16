using TicketDetailsExtractor.AiService;
using TicketDetailsExtractor.AiService.Factory;
using TicketDetailsExtractor.DTO;
using TicketDetailsExtractor.ExternalServices;

namespace TicketDetailsExtractor.Services
{
	public class VoiceMessageProcessingService : IVoiceMessageProcessingService
	{
		private readonly VoiceConverterService _voiceConverterService;
		private readonly IAiChatService _chatService;

		public VoiceMessageProcessingService(IAiChatServiceFactory aiChatServiceFactory, VoiceConverterService voiceConverter)
		{
			_chatService = aiChatServiceFactory.GetService(AiChatServiceType.VoiceMessage);
			_voiceConverterService = voiceConverter;
		}

		public async Task<TicketDetailsDto> ExtractDetails(byte[] audio)
		{
			var textMessage = await GetTextFromAudioMessage(audio);
			var responce = await _chatService.GetLLMResponse<TicketDetailsDto>(textMessage);

			return responce;
		}

		private async Task<string> GetTextFromAudioMessage(byte[] data)
		{
			var uploadedAudioUrl = await _voiceConverterService.UploadFile(data);
			var transcriptId = await _voiceConverterService.SubmitTranscriptRequest(uploadedAudioUrl);
			var result = await _voiceConverterService.GetTranscriptText(transcriptId);

			return result;
		}
	}
}
