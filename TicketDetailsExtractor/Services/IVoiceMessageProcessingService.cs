using TicketDetailsExtractor.DTO;

namespace TicketDetailsExtractor.Services
{
	public interface IVoiceMessageProcessingService
	{
		Task<TicketDetailsDto> ExtractDetails(byte[] audio);
	}
}
