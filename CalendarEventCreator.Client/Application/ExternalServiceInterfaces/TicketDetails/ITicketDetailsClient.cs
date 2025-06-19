using CalendarEventCreator.Client.Application.Models;

namespace CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails
{
	public interface ITicketDetailsClient
	{
		Task<Guid> SubmitTicketDetailsRequestAsync(FileDetails file);
		Task<TicketDetailsDto> PollForResultsAsync(Guid requestGuid, CancellationToken cancellationToken);
	}
}
