using Authorization.Application.Authorization.Services;
using MediatR;

namespace Authorization.Application.UseCases.GenerateAuthUrl
{
	public class GenerateGoogleAuthUrlQueryHandler : IRequestHandler<GenerateGoogleAuthUrlQuery, string>
	{
		private readonly IOAuthService _oauthService;

		public GenerateGoogleAuthUrlQueryHandler(IOAuthService oauthService)
		{
			_oauthService = oauthService;
		}

		public Task<string> Handle(GenerateGoogleAuthUrlQuery request, CancellationToken cancellationToken)
		{
			string userId = request.State;
			return Task.FromResult(_oauthService.GenerateAuthorizationUrl(request.State));
		}
	}
}
