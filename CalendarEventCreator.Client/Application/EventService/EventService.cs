using CalendarEventCreator.Client.Application.Models;
using CalendarEventCreator.Client.Application.UseCases;
using CalendarEventCreator.Client.Domain.Entities;
using Shared.Core;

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

		public async Task<Result<CalendarEvent, Unit>> CreateEventFromAttachment(long userId, FileDetails fileDetails, CancellationToken cancellationToken)
		{
			var ticketDetails = await _getEventDetailsUseCase.ExtractDetails(fileDetails, cancellationToken);

			if (ticketDetails.IsFailure)
			{
				return Result<CalendarEvent, Unit>.FailureResult(Unit.Value);
			}

			var uploadDocResult = await _uploadUserDocumentUseCase.Process(userId, fileDetails);

			var newEvent = new CalendarEventBuilder()
				.WithUserId(userId)
				.WithName(ticketDetails.Success.EventName)
				.WithLocation(ticketDetails.Success.EventPlaceAddress)
				.WithDateTime(ticketDetails.Success.EventDateTime)
				.WithAttachment(new Attachment(fileDetails.FileName, uploadDocResult.Url))
				.Build();

			return Result<CalendarEvent, Unit>.SuccessResult(newEvent);
		}
	}
}
