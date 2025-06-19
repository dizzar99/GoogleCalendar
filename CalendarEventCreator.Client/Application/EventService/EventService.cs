using CalendarEventCreator.Client.Application.Models;
using CalendarEventCreator.Client.Application.UseCases;
using CalendarEventCreator.Client.Domain.Entities;

namespace CalendarEventCreator.Client.Application.EventService
{
	public class EventService : IEventService
	{
		private readonly GetEventDetailsFromAttachmentUseCase _getEventDetailsUseCase;
		private readonly UploadUserDocumentUseCase _uploadUserDocumentUseCase;

		public EventService(
			GetEventDetailsFromAttachmentUseCase getEventDetailsUseCase,
			UploadUserDocumentUseCase uploadUserDocumentUseCase)
		{
			_getEventDetailsUseCase = getEventDetailsUseCase;
			_uploadUserDocumentUseCase = uploadUserDocumentUseCase;
		}

		public async Task<CalendarEvent> CreateEventFromAttachment(long userId, FileDetails fileDetails, CancellationToken cancellationToken)
		{
			var ticketDetails = await _getEventDetailsUseCase.ExtractDetails(fileDetails, cancellationToken);
			var uploadDocResult = await _uploadUserDocumentUseCase.Process(userId, fileDetails);

			var newEvent = new CalendarEventBuilder()
				.WithUserId(userId)
				.WithName(ticketDetails.EventName)
				.WithLocation(ticketDetails.EventPlaceAddress)
				.WithDateTime(ticketDetails.EventDateTime)
				.WithAttachment(new Attachment(fileDetails.FileName, uploadDocResult.Url))
				.Build();

			return newEvent;
		}
	}
}
