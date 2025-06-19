using CalendarEventCreator.Client.Application.ExternalServiceInterfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CalendarEventCreator.Client.ExternalServices.Authorization
{
	public class AuthorizationClient : IAuthorizationClient
	{
		private readonly HttpClient _httpClient;

		public AuthorizationClient(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		public async Task<string> GetAccessTokenAsync(string userGuid)
		{
			var response = await _httpClient.GetAsync($"users/{userGuid}/accessToken");
			response.EnsureSuccessStatusCode();

			var responseBody = await response.Content.ReadAsStringAsync();
			var responseJson = JsonSerializer.Deserialize<TokenResponse>(responseBody);

			return responseJson.AccessToken;
		}

		public async Task<string> GetAuthenticationUrl(string userGuid)
		{
			var response = await _httpClient.GetAsync($"auth/url?userId={userGuid}");
			var responseBody = await response.Content.ReadAsStringAsync();
			var responseJson = JsonSerializer.Deserialize<AuthUrlResponce>(responseBody);

			return responseJson.AuthUrl;
		}

		private class TokenResponse
		{
			[JsonPropertyName("accessToken")]
			public string AccessToken { get; set; }
		}

		private class AuthUrlResponce
		{
			[JsonPropertyName("url")]
			public string AuthUrl { get; set; }
		}
	}
}
