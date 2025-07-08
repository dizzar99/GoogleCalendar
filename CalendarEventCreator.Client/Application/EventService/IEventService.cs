using CalendarEventCreator.Client.Application.Models;
using CalendarEventCreator.Client.Domain.Entities;
using Shared.Core;

namespace CalendarEventCreator.Client.Application.EventService
{
	public interface IEventService
	{
		Task<Result<CalendarEvent, Unit>> CreateEventFromAttachment(long userId, FileDetails fileDetails, CancellationToken cancellationToken);
	}
}
