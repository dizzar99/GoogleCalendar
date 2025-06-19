namespace Authorization.Application.Services.CSRFToken
{
	public interface ICSRFTokenService
	{
		string GenerateToken(string userId);
		bool TryValidateToken(string receivedToken, out string userId);
	}
}
