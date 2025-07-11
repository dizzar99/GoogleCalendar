using CalendarEventCreator.Client.Application.ExternalServiceInterfaces;
using CalendarEventCreator.Client.Application.Models;
using CalendarEventCreator.Client.Domain.Entities;
using System.Diagnostics;

namespace CalendarEventCreator.Client.Application.UseCases
{
	public class CreateCalendarEventUseCase(IAuthorizationClient _authorizationClient, ICalendarEventService _calendarService, ActivitySource _activitySource)
	{
		public async Task<EventCreationResult> Process(CalendarEvent calendarEvent)
		{
			using var activity = _activitySource.StartActivity("Calendar event creation.");
			activity?.SetTag("user.id", calendarEvent.UserId);

			var accessToken = await _authorizationClient.GetAccessTokenAsync(calendarEvent.UserId.ToString());
			var eventCreationResult = await _calendarService.CreateEvent(accessToken, calendarEvent);

			return eventCreationResult;
		}
	}
}
