using CalendarEventCreator.Client.Application.ExternalServiceInterfaces;
using CalendarEventCreator.Client.Application.Models;
using CalendarEventCreator.Client.Domain.Entities;

namespace CalendarEventCreator.Client.Application.UseCases
{
	public class CreateCalendarEventUseCase
	{
		private readonly IAuthorizationClient _authorizationClient;
		private readonly ICalendarEventService _calendarCreator;

		public CreateCalendarEventUseCase(
			ICalendarEventService calendarCreator,
			IAuthorizationClient authorizationClient)
		{
			_authorizationClient = authorizationClient;
			_calendarCreator = calendarCreator;
		}
		public async Task<EventCreationResult> Process(CalendarEvent calendarEvent)
		{
			var accessToken = await _authorizationClient.GetAccessTokenAsync(calendarEvent.UserId.ToString());
			var eventCreationResult = await _calendarCreator.CreateEvent(accessToken, calendarEvent);

			return eventCreationResult;
		}
	}
}
