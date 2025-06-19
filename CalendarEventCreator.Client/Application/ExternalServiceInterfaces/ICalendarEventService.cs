using CalendarEventCreator.Client.Application.Models;
using CalendarEventCreator.Client.Domain.Entities;

namespace CalendarEventCreator.Client.Application.ExternalServiceInterfaces
{
	public interface ICalendarEventService
	{
		Task<EventCreationResult> CreateEvent(string accessToken, CalendarEvent calendarEvent);
	}
}
