
using Microsoft.Extensions.AI;
using System.Diagnostics;
using System.Text.Json;

namespace TicketDetailsExtractor.AiService
{
	public abstract class AiChatService(IChatClient _client, ILogger<AiChatService> _logger, ActivitySource _activitySource) : IAiChatService
	{
		public async Task<T> GetLLMResponse<T>(string input)
		{
			using var activity = _activitySource.StartActivity("LLM request");

			var systemMessage = GetSystemMessage();

			var messages = new List<ChatMessage>
			{
				new ChatMessage(ChatRole.System, systemMessage),
				new ChatMessage(ChatRole.User, input)
			};

			var response = await _client.GetResponseAsync(messages);

			return ParseResponse<T>(response);
		}

		protected abstract string GetSystemMessage();

		private T ParseResponse<T>(ChatResponse response)
		{
			try
			{
				return JsonSerializer.Deserialize<T>(response.Text);
			}
			catch (JsonException ex)
			{
				throw new InvalidOperationException("Failed to parse LLM response.", ex);
			}
		}
	}
}
