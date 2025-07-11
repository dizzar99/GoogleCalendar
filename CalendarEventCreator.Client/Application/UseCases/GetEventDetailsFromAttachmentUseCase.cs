using CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails;
using CalendarEventCreator.Client.Application.Models;
using Shared.Core;
using System.Diagnostics;

namespace CalendarEventCreator.Client.Application.UseCases
{
	public class GetEventDetailsFromAttachmentUseCase(ITicketDetailsClient _ticketClient, ActivitySource _activitySource)
	{
		public async Task<Result<TicketDetailsDto, Unit>> ExtractDetails(FileDetails fileDetails, CancellationToken cancellationToken)
		{
			using var activity = _activitySource.StartActivity("Getting event details from attachment.");
			activity?.SetTag("file.size", fileDetails.File.Length);

			var requestGuid = await _ticketClient.SubmitTicketDetailsRequestAsync(fileDetails);
			var ticketDetails = await _ticketClient.PollForResultsAsync(requestGuid, cancellationToken);

			return ticketDetails;
		}
	}
}
