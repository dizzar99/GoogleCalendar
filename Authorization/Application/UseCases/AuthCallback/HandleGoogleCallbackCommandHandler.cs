using Authorization.Application.Authorization.Services;
using Authorization.Domain.AggregateModels;
using Authorization.Domain.Interfaces;
using MediatR;

namespace Authorization.Application.UseCases.AuthCallback
{
	public class HandleGoogleCallbackCommandHandler : IRequestHandler<HandleGoogleCallbackCommand>
	{
		private readonly IOAuthService _oauthService;
		private readonly IUserRepository _userRepository;

		public HandleGoogleCallbackCommandHandler(
			IOAuthService oauthService,
			IUserRepository userRepository)
		{
			_oauthService = oauthService;
			_userRepository = userRepository;
		}

		public async Task Handle(HandleGoogleCallbackCommand request, CancellationToken cancellationToken)
		{
			var tokens = await _oauthService.ExchangeCodeForTokensAsync(request.Code);

			var user = await _userRepository.GetByIdAsync(request.State);
			if (user == null)
			{
				user = new User(request.State);
				await _userRepository.AddAsync(user);
			}

			user.LinkGoogleAccount(tokens);

			await _userRepository.UnitOfWork.SaveEntitiesAsync();
		}
	}
}
