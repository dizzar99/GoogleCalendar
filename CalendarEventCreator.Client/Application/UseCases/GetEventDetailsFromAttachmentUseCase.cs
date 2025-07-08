using CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails;
using CalendarEventCreator.Client.Application.Models;
using Shared.Core;

namespace CalendarEventCreator.Client.Application.UseCases
{
	public class GetEventDetailsFromAttachmentUseCase(ITicketDetailsClient _ticketClient)
	{
		public async Task<Result<TicketDetailsDto, Unit>> ExtractDetails(FileDetails fileDetails, CancellationToken cancellationToken)
		{
			var requestGuid = await _ticketClient.SubmitTicketDetailsRequestAsync(fileDetails);
			var ticketDetails = await _ticketClient.PollForResultsAsync(requestGuid, cancellationToken);

			return ticketDetails;
		}
	}
}
