namespace CalendarEventCreator.Client.Telegram
{
	public enum UserState
	{
		None,
		AwaitingEventName,
		AwaitingEventLocation,
		AwaitingEventDate,
		AwaitingAttachment
	}
}
