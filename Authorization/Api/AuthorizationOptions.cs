namespace Authorization.Api
{
	public class AuthorizationOptions
	{
		public required string ClientId { get; set; }
		public required string ClientSecret { get; set; }
		public required string AuthorizationEndpoint { get; set; }
		public required string TokenEndpoint { get; set; }
		public required string RedirectUri { get; set; }
		public required string Scope { get; set; }
	}
}
