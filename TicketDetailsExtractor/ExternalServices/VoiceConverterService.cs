using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace TicketDetailsExtractor.ExternalServices
{
	public class VoiceConverterService(HttpClient _httpClient)
	{
		public async Task<string> UploadFile(byte[] data)
		{
			using var fileStream = new MemoryStream(data);
			using var fileContent = new StreamContent(fileStream);

			fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

			using var response = await _httpClient.PostAsync("v2/upload", fileContent);

			response.EnsureSuccessStatusCode();
			var jsonDoc = await response.Content.ReadFromJsonAsync<JsonDocument>();

			return jsonDoc?.RootElement.GetProperty("upload_url").GetString() ??
				   throw new InvalidOperationException("Failed to get upload URL from response");
		}

		public async Task<string> SubmitTranscriptRequest(string audioFileUrl)
		{
			var requestData = new
			{
				audio_url = audioFileUrl,
				speech_model = "universal",
				language_code = "ru",
			};

			var jsonContent = new StringContent(
				JsonSerializer.Serialize(requestData),
				Encoding.UTF8,
			"application/json");

			using var transcriptResponse = await _httpClient.PostAsync("v2/transcript", jsonContent);
			var transcriptResponseBody = await transcriptResponse.Content.ReadAsStringAsync();
			var transcriptData = JsonSerializer.Deserialize<JsonElement>(transcriptResponseBody);

			if (!transcriptData.TryGetProperty("id", out JsonElement idElement))
			{
				throw new Exception("Failed to get transcript ID");
			}

			string transcriptId = idElement.GetString() ?? throw new Exception("Transcript ID is null");

			return transcriptId;
		}

		public async Task<string> GetTranscriptText(string transcriptId)
		{
			while (true)
			{
				using var pollingResponse = await _httpClient.GetAsync($"v2/transcript/{transcriptId}");
				var pollingResponseBody = await pollingResponse.Content.ReadAsStringAsync();
				var transcriptionResult = JsonSerializer.Deserialize<JsonElement>(pollingResponseBody);

				if (!transcriptionResult.TryGetProperty("status", out JsonElement statusElement))
				{
					throw new Exception("Failed to get transcription status");
				}

				string status = statusElement.GetString() ?? throw new Exception("Status is null");

				if (status == "completed")
				{
					if (!transcriptionResult.TryGetProperty("text", out JsonElement textElement))
					{
						throw new Exception("Failed to get transcript text");
					}

					string transcriptText = textElement.GetString() ?? string.Empty;
					return transcriptText;
				}
				else if (status == "error")
				{
					string errorMessage = transcriptionResult.TryGetProperty("error", out JsonElement errorElement)
						? errorElement.GetString() ?? "Unknown error"
						: "Unknown error";

					throw new Exception($"Transcription failed: {errorMessage}");
				}
				else
				{
					await Task.Delay(3000);
				}
			}
		}
	}
}
