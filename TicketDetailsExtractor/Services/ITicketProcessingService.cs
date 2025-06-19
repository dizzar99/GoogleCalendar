using TicketDetailsExtractor.DTO;

namespace TicketDetailsExtractor.Services
{
	public interface ITicketProcessingService
	{
		Task<TicketDetailsDto> ExtractEventDetailsAsync(byte[] ticketFile);
	}
}
