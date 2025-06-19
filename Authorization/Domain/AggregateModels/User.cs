using Authorization.Domain.Abstractions;
using Authorization.Domain.Events;
using Authorization.Domain.ValueObjects;

namespace Authorization.Domain.AggregateModels
{
	public class User : Entity
	{
		public bool GoogleAccountLinked { get; private set; }
		public OAuthTokens? Tokens { get; private set; }

		public User(string id) : base(id)
		{
			GoogleAccountLinked = false;
			Tokens = default;
		}

		public void UpdateTokens(OAuthTokens tokens)
		{
			Tokens = tokens;
		}

		public void LinkGoogleAccount(OAuthTokens tokens)
		{
			GoogleAccountLinked = true;
			Tokens = tokens;

			AddDomainEvent(new AccountLinkedDomainEvent(Id));
		}

		public void UnlinkGoogleAccount()
		{
			GoogleAccountLinked = false;
			Tokens = null;
		}
	}
}
