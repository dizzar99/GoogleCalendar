using MediatR;

namespace Authorization.Domain.Events
{
	public class AccountLinkedDomainEvent : INotification
	{
		public string UserId { get; set; }

		public AccountLinkedDomainEvent(string userId)
		{
			UserId = userId;
		}
	}
}
