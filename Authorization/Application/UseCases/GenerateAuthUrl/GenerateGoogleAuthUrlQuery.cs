using MediatR;

namespace Authorization.Application.UseCases.GenerateAuthUrl
{
	public class GenerateGoogleAuthUrlQuery : IRequest<string>
	{
		public string State { get; }

		public GenerateGoogleAuthUrlQuery(string state)
		{
			State = state;
		}
	}
}
