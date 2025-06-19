using Authorization.Domain.ValueObjects;
using MediatR;

namespace Authorization.Application.UseCases.RefreshTokens

{
	public class RefreshTokensCommand : IRequest<OAuthTokens>
	{
		public string UserId { get; set; }
		public RefreshTokensCommand(string userId)
		{
			UserId = userId;
		}
	}
}
