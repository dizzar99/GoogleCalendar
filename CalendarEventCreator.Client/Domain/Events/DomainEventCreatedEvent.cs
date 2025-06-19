using CalendarEventCreator.Client.Domain.Entities;
using MediatR;

namespace CalendarEventCreator.Client.Domain.Events
{
	public class DomainEventCreatedEvent : INotification
	{
		public CalendarEvent Event{ get; set; }

		public DomainEventCreatedEvent(CalendarEvent calendarEvent)
		{
			Event = calendarEvent;
		}
	}
}
