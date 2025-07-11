using CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails;
using Shared.Core;
using System.Diagnostics;

namespace CalendarEventCreator.Client.Application.UseCases
{
	public class GetEventDetailsFromVoiceMessageUseCase(ITicketDetailsClient _ticketClient, ActivitySource _activitySource)
	{
		public async Task<Result<TicketDetailsDto, Unit>> ExtractDetails(byte[] audio, CancellationToken cancellationToken)
		{
			using var activity = _activitySource.StartActivity("Getting event details from voice message.");
			activity?.SetTag("audio.size", audio.Length);

			var requestGuid = await _ticketClient.SubmitVoiceMessage(audio);
			var ticketDetails = await _ticketClient.PollForResultsAsync(requestGuid, cancellationToken);

			return ticketDetails;
		}
	}
}
