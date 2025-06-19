namespace CalendarEventCreator.Client.Application.ExternalServiceInterfaces
{
	public interface IAuthorizationClient
	{
		Task<string> GetAccessTokenAsync(string userGuid);
		Task<string> GetAuthenticationUrl(string userGuid);
	}
}
