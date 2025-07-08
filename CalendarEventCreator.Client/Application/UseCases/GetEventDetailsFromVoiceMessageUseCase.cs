using CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails;
using Shared.Core;

namespace CalendarEventCreator.Client.Application.UseCases
{
	public class GetEventDetailsFromVoiceMessageUseCase(ITicketDetailsClient _ticketClient)
	{
		public async Task<Result<TicketDetailsDto, Unit>> ExtractDetails(byte[] audio, CancellationToken cancellationToken)
		{
			var requestGuid = await _ticketClient.SubmitVoiceMessage(audio);
			var ticketDetails = await _ticketClient.PollForResultsAsync(requestGuid, cancellationToken);

			return ticketDetails;
		}
	}
}
