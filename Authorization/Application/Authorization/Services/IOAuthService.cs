using Authorization.Domain.ValueObjects;

namespace Authorization.Application.Authorization.Services
{
	public interface IOAuthService
	{
		string GenerateAuthorizationUrl(string state);
		Task<OAuthTokens> ExchangeCodeForTokensAsync(string authorizationCode);
		Task<OAuthTokens> RefreshTokensAsync(string refreshToken);
	}
}
