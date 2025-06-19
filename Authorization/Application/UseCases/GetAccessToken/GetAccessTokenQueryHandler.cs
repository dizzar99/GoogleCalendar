using Authorization.Application.UseCases.RefreshTokens;
using Authorization.Domain.Interfaces;
using MediatR;

namespace Authorization.Application.UseCases.GetAccessToken
{
	public class GetAccessTokenQueryHandler(
		IUserRepository _userRepository, 
		ISender _sender, 
		ILogger<GetAccessTokenQueryHandler> _logger) : IRequestHandler<GetAccessTokenQuery, string>
	{
		public async Task<string> Handle(GetAccessTokenQuery request, CancellationToken cancellationToken)
		{
			_logger.LogDebug("Getting accessToken for userId: {userId}", request.UserId);
			var user = await _userRepository.GetByIdAsync(request.UserId);

			var tokens = user.Tokens;

			if (tokens.IsExpired)
			{
				_logger.LogDebug("AccessToken for userId: {userId} has expired", request.UserId);

				var command = new RefreshTokensCommand(request.UserId);
				var updatedTokens = await _sender.Send(command);
				return updatedTokens.AccessToken;
			}

			return tokens.AccessToken;
		}
	}
}
