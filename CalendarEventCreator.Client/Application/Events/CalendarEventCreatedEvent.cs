using CalendarEventCreator.Client.Application.Models;
using MediatR;

namespace CalendarEventCreator.Client.Application.Events
{
	public class CalendarEventCreatedEvent : INotification
	{
		public EventCreationResult CreationResult { get; set; }
	}
}
