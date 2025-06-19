using Authorization.Domain.Events;
using MediatR;

namespace Authorization.Application.DomainEventHandlers
{
	public class AccountLinkedDomainEventHandler(ILogger<AccountLinkedDomainEventHandler> _logger) : INotificationHandler<AccountLinkedDomainEvent>
	{
		public Task Handle(AccountLinkedDomainEvent notification, CancellationToken cancellationToken)
		{
			_logger.LogInformation("Tokens for account {account} have been received", notification.UserId);
			return Task.CompletedTask;
		}
	}
}
