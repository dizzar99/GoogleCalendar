using Authorization.Application.Authorization.Services;
using Authorization.Domain.Interfaces;
using Authorization.Domain.ValueObjects;
using MediatR;

namespace Authorization.Application.UseCases.RefreshTokens
{
	public class RefreshTokensCommandHandler(
		IOAuthService _oauthService, 
		IUserRepository _userRepository,
		ILogger<RefreshTokensCommandHandler> _logger) : IRequestHandler<RefreshTokensCommand, OAuthTokens>
	{
		public async Task<OAuthTokens> Handle(RefreshTokensCommand request, CancellationToken cancellationToken)
		{
			_logger.LogDebug("Refreshing tokens for userId: {userId}", request.UserId);

			var user = await _userRepository.GetByIdAsync(request.UserId);

			var updatedTokens = await _oauthService.RefreshTokensAsync(user.Tokens.RefreshToken);

			user.UpdateTokens(updatedTokens);

			await _userRepository.UnitOfWork.SaveEntitiesAsync();

			_logger.LogInformation("Updated tokens for user: '{userId}' completed successfully.", request.UserId);

			return updatedTokens;
		}
	}
}
