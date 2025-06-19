using MediatR;

namespace Authorization.Application.Services
{
	public interface IDomainEventPublisher
	{
		Task Publish(INotification notification);
	}
}
