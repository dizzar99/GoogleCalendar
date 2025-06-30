using CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails;
using CalendarEventCreator.Client.Application.Models;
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

		public async Task<TicketDetailsDto> PollForResultsAsync(Guid requestGuid, CancellationToken cancellationToken)
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				var response = await _httpClient.GetAsync($"tickets/result/{requestGuid}");
				response.EnsureSuccessStatusCode();

				var responseBody = await response.Content.ReadAsStringAsync();
				var status = JsonSerializer.Deserialize<TicketStatusResponse>(responseBody);

				if (status.IsFinished)
				{
					return status.Result;
				}

				await Task.Delay(3000, cancellationToken);
			}

			throw new TaskCanceledException("Polling was canceled.");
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
