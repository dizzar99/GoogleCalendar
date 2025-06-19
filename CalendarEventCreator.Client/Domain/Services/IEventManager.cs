using CalendarEventCreator.Client.Domain.Entities;

namespace CalendarEventCreator.Client.Domain.Services
{
	public interface IEventManager
	{
		Task SaveEvent(CalendarEvent @event);
	}
}
