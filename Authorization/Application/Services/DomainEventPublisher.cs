using MediatR;

namespace Authorization.Application.Services
{
	public class DomainEventPublisher(IPublisher _publisher) : IDomainEventPublisher
	{
		public async Task Publish(INotification notification)
		{
			await _publisher.Publish(notification);
		}
	}
}
