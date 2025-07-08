using TicketDetailsExtractor.AiService;
using TicketDetailsExtractor.DTO;
using TicketDetailsExtractor.ExternalServices;

namespace TicketDetailsExtractor.Services
{
	public class VoiceMessageProcessingService : IVoiceMessageProcessingService
	{
		private readonly VoiceConverterService _voiceConverterService;
		private readonly IAiChatService _chatService;

		public VoiceMessageProcessingService(IServiceProvider provider, VoiceConverterService voiceConverter)
		{
			_chatService = provider.GetRequiredKeyedService<IAiChatService>(VoiceMessageAiChatService.ServiceKey);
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
