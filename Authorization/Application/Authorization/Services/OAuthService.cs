using Authorization.Api;
using Authorization.Application.Authorization.Models;
using Authorization.Domain.Exceptions;
using Authorization.Domain.ValueObjects;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Authorization.Application.Authorization.Services
{
	public class OAuthService : IOAuthService
	{
		private readonly AuthorizationOptions _options;
		private readonly HttpClient _httpClient;

		public OAuthService(IOptions<AuthorizationOptions> options, HttpClient httpClient)
		{
			_options = options.Value;
			_httpClient = httpClient;
		}

		public string GenerateAuthorizationUrl(string state)
		{
			return $"{_options.AuthorizationEndpoint}?" +
				   $"client_id={_options.ClientId}&" +
				   $"redirect_uri={Uri.EscapeDataString(_options.RedirectUri)}&" +
				   $"response_type=code&" +
				   $"scope={Uri.EscapeDataString(_options.Scope)}&" +
				   $"state={Uri.EscapeDataString(state)}&" +
				   $"access_type=offline&" +
				   $"prompt=consent";
		}

		public async Task<OAuthTokens> ExchangeCodeForTokensAsync(string authorizationCode)
		{
			var payload = new Dictionary<string, string>
			{
				{ "code", authorizationCode },
				{ "client_id", _options.ClientId },
				{ "client_secret", _options.ClientSecret },
				{ "redirect_uri", _options.RedirectUri },
				{ "grant_type", "authorization_code" }
			};

			var response = await _httpClient.PostAsync(_options.TokenEndpoint, new FormUrlEncodedContent(payload));

			response.EnsureSuccessStatusCode();

			var responseContent = await response.Content.ReadAsStringAsync();
			var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseContent);

			if (tokenResponse is null)
			{
				throw new InvalidTokenException();
			}

			return new OAuthTokens(tokenResponse.AccessToken, tokenResponse.RefreshToken, tokenResponse.ExpiresAt);

		}

		public async Task<OAuthTokens> RefreshTokensAsync(string refreshToken)
		{
			var payload = new Dictionary<string, string>
			{
				{ "refresh_token", refreshToken },
				{ "client_id", _options.ClientId },
				{ "client_secret", _options.ClientSecret },
				{ "grant_type", "refresh_token" }
			};

			var response = await _httpClient.PostAsync(_options.TokenEndpoint, new FormUrlEncodedContent(payload));

			response.EnsureSuccessStatusCode();

			var responseContent = await response.Content.ReadAsStringAsync();
			var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseContent);

			if (tokenResponse is null)
			{
				throw new InvalidTokenException();
			}

			return new OAuthTokens(tokenResponse.AccessToken, refreshToken, tokenResponse.ExpiresAt);
		}
	}
}
