using CalendarEventCreator.Client.Application.Events;
using CalendarEventCreator.Client.Application.UseCases;
using CalendarEventCreator.Client.Domain.Events;
using MediatR;

namespace CalendarEventCreator.Client.Application.DomainHandlers
{
	public class DomainEventCreatedEventHandler(CreateCalendarEventUseCase createEvent, IPublisher _publisher) : INotificationHandler<DomainEventCreatedEvent>
	{
		public async Task Handle(DomainEventCreatedEvent notification, CancellationToken cancellationToken)
		{
			var createdEvent = await createEvent.Process(notification.Event);

			var domainEvent = new CalendarEventCreatedEvent
			{
				CreationResult = createdEvent
			};

			await _publisher.Publish(domainEvent);
		}
	}
}
