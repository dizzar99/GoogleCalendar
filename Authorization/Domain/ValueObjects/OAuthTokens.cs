namespace Authorization.Domain.ValueObjects
{
	public class OAuthTokens
	{
		public string AccessToken { get; private set; }
		public string RefreshToken { get; private set; }
		public DateTime ExpiresAt { get; private set; }

		public OAuthTokens(string accessToken, string refreshToken, DateTime expiresAt)
		{
			AccessToken = accessToken;
			RefreshToken = refreshToken;
			ExpiresAt = expiresAt;
		}

		public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
	}
}
