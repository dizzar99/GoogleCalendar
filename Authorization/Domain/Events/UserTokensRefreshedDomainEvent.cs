using MediatR;

namespace Authorization.Domain.Events
{
	public class UserTokensRefreshedDomainEvent : INotification
	{
		public string UserId { get; set; }

		public UserTokensRefreshedDomainEvent(string userId)
		{
			UserId = userId;
		}
	}
}
