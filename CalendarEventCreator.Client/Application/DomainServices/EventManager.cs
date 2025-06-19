using CalendarEventCreator.Client.Domain.Entities;
using CalendarEventCreator.Client.Domain.Services;
using MediatR;

namespace CalendarEventCreator.Client.Application.DomainServices
{
	public class EventManager : IEventManager
	{
		private readonly IPublisher _publisher;

		public EventManager(IPublisher publisher)
		{
			_publisher = publisher;
		}

		public async Task SaveEvent(CalendarEvent @event)
		{
			var domainEvents = @event.DomainEvents;

			foreach (var domainEvent in domainEvents)
			{
				await _publisher.Publish(domainEvent);
			}

			@event.ClearDomainEvents();
		}
	}
}
