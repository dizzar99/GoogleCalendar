using MediatR;

namespace Authorization.Application.UseCases.GetAccessToken
{
	public class GetAccessTokenQuery : IRequest<string>
	{
		public string UserId { get; set; }

		public GetAccessTokenQuery(string userId)
		{
			UserId = userId;
		}
	}
}
