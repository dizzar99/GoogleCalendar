using CalendarEventCreator.Client.Application.Events;
using CalendarEventCreator.Client.Telegram.Services;
using MediatR;

namespace CalendarEventCreator.Client.Telegram.EventHandlers
{
	public class CalendarEventCreatedEventHandler(ITelegramMessageSender _sender) : INotificationHandler<CalendarEventCreatedEvent>
	{
		public async Task Handle(CalendarEventCreatedEvent notification, CancellationToken cancellationToken)
		{
			var template = Messages.EventCreated(notification.CreationResult.EventUrl);

			await _sender.SendAsync(notification.CreationResult.UserId, template);
		}
	}
}
