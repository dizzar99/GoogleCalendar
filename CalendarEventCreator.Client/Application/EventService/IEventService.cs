using CalendarEventCreator.Client.Application.Models;
using CalendarEventCreator.Client.Domain.Entities;

namespace CalendarEventCreator.Client.Application.EventService
{
	public interface IEventService
	{
		Task<CalendarEvent> CreateEventFromAttachment(long userId, FileDetails fileDetails, CancellationToken cancellationToken);
	}
}
