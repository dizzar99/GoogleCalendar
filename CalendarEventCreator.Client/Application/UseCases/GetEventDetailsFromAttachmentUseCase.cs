using CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails;
using CalendarEventCreator.Client.Application.Models;

namespace CalendarEventCreator.Client.Application.UseCases
{
	public class GetEventDetailsFromAttachmentUseCase(ITicketDetailsClient _ticketClient)
	{
		public async Task<TicketDetailsDto> ExtractDetails(FileDetails fileDetails, CancellationToken cancellationToken)
		{
			var requestGuid = await _ticketClient.SubmitTicketDetailsRequestAsync(fileDetails);
			var ticketDetails = await _ticketClient.PollForResultsAsync(requestGuid, cancellationToken);

			return ticketDetails;
		}
	}
}
