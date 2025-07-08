using CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails;
using CalendarEventCreator.Client.Application.Models;
using Shared.Core;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CalendarEventCreator.Client.ExternalServices.TicketDetails
{
	public class TicketDetailsClient : ITicketDetailsClient
	{
		private readonly HttpClient _httpClient;

		public TicketDetailsClient(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		public async Task<Guid> SubmitVoiceMessage(byte[] file)
		{
			using var content = new MultipartFormDataContent();
			using var memoryStream = new MemoryStream(file);
			var streamContent = new StreamContent(memoryStream);

			content.Add(streamContent, "voiceMessage", "test.mp3");

			var response = await _httpClient.PostAsync("audio/extract", content);

			response.EnsureSuccessStatusCode();

			var responseBody = await response.Content.ReadAsStringAsync();
			var responseJson = JsonSerializer.Deserialize<SubmitTicketResponse>(responseBody);

			return responseJson.RequestId;
		}

		public async Task<Guid> SubmitTicketDetailsRequestAsync(FileDetails file)
		{
			using var content = new MultipartFormDataContent();
			using var memoryStream = new MemoryStream(file.File);
			var streamContent = new StreamContent(memoryStream);
			streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.MimeType);

			content.Add(streamContent, "ticketFile", file.FileName);

			var response = await _httpClient.PostAsync("tickets/extract", content);

			response.EnsureSuccessStatusCode();

			var responseBody = await response.Content.ReadAsStringAsync();
			var responseJson = JsonSerializer.Deserialize<SubmitTicketResponse>(responseBody);

			return responseJson.RequestId;
		}

		public async Task<Result<TicketDetailsDto, Unit>> PollForResultsAsync(Guid requestGuid, CancellationToken cancellationToken)
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				var response = await _httpClient.GetAsync($"result/{requestGuid}");
				response.EnsureSuccessStatusCode();

				var responseBody = await response.Content.ReadAsStringAsync();
				var status = JsonSerializer.Deserialize<TicketStatusResponse>(responseBody);

				if (status.IsFinished)
				{
					if (status.Status == TicketStatus.Completed)
					{
						return Result<TicketDetailsDto, Unit>.SuccessResult(status.Result);
					}

					return Result<TicketDetailsDto, Unit>.FailureResult(Unit.Value);
				}

				await Task.Delay(3000, cancellationToken);
			}

			return Result<TicketDetailsDto, Unit>.FailureResult(Unit.Value);
		}

		private class SubmitTicketResponse
		{
			[JsonPropertyName("result")]
			public Guid RequestId { get; set; }
		}

		private class TicketStatusResponse
		{
			[JsonPropertyName("status")]
			public TicketStatus Status { get; set; }
			[JsonPropertyName("result")]

			public TicketDetailsDto Result { get; set; }

			public bool IsFinished => Status == TicketStatus.Completed || Status == TicketStatus.Failed;
		}

		private enum TicketStatus
		{
			Submitted,
			Processing,
			Completed,
			Failed
		}
	}
}
