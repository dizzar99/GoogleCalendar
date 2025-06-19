using MediatR;

namespace Authorization.Application.UseCases.AuthCallback
{
	public class HandleGoogleCallbackCommand : IRequest
	{
		public string Code { get; }
		public string State { get; }

		public HandleGoogleCallbackCommand(string code, string state)
		{
			Code = code;
			State = state;
		}
	}
}
