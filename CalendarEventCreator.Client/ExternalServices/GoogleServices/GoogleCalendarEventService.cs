using CalendarEventCreator.Client.Application.ExternalServiceInterfaces;
using CalendarEventCreator.Client.Application.Models;
using CalendarEventCreator.Client.Domain.Entities;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;

namespace CalendarEventCreator.Client.ExternalServices.GoogleServices
{
	public class GoogleCalendarEventService : ICalendarEventService
	{
		public async Task<EventCreationResult> CreateEvent(string accessToken, CalendarEvent @event)
		{
			var credential = GoogleCredential.FromAccessToken(accessToken);

			var calendarService = new CalendarService(new BaseClientService.Initializer
			{
				HttpClientInitializer = credential,
				ApplicationName = "GoogleDriveFileUploadService"
			});

			var calendarEvent = new Event
			{
				Summary = @event.Name,
				Location = @event.Location,
				Start = new EventDateTime
				{
					
					DateTimeDateTimeOffset = @event.DateTime,
					TimeZone = "UTC"
				},
				End = new EventDateTime
				{
					DateTimeDateTimeOffset = @event.DateTime.AddHours(2),
					TimeZone = "UTC"
				},

				Attachments = @event.Attachment is not null ? new List<EventAttachment>
					{
						new EventAttachment
						{
							FileUrl = @event.Attachment.Url,
							Title = @event.Attachment.FileName
						}
					} : null
			};

			var insertRequest = calendarService.Events.Insert(calendarEvent, "primary");
			insertRequest.SupportsAttachments = @event.Attachment is not null;
			var createdEvent = await insertRequest.ExecuteAsync();

			var result = new EventCreationResult
			{
				UserId = @event.UserId,
				EventUrl = createdEvent.HtmlLink
			};

			return result;
		}
	}
}
