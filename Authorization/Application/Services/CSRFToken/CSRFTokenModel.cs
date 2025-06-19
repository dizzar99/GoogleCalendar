namespace Authorization.Application.Services.CSRFToken
{
	public class CSRFTokenModel
	{
		public required string Token { get; set; }
		public required string UserId { get; set; }
	}
}
