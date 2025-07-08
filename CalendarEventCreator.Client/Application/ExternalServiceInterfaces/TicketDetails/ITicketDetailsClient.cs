using CalendarEventCreator.Client.Application.Models;
using Shared.Core;

namespace CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails
{
	public interface ITicketDetailsClient
	{
		Task<Guid> SubmitTicketDetailsRequestAsync(FileDetails file);
		Task<Result<TicketDetailsDto, Unit>> PollForResultsAsync(Guid requestGuid, CancellationToken cancellationToken);
		Task<Guid> SubmitVoiceMessage(byte[] file);
	}
}
