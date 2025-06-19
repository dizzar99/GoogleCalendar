namespace CalendarEventCreator.Client.Domain.Entities
{
	public class CalendarEventBuilder
	{
		private long _userId;
		private string _name;
		private string _location;
		private DateTime _dateTime;
		private Attachment _attachment;

		public CalendarEventBuilder WithUserId(long userId)
		{
			_userId = userId;
			return this;
		}

		public CalendarEventBuilder WithName(string name)
		{
			_name = name;
			return this;
		}

		public CalendarEventBuilder WithLocation(string location)
		{
			_location = location;
			return this;
		}

		public CalendarEventBuilder WithDateTime(DateTime dateTime)
		{
			_dateTime = dateTime;
			return this;
		}

		public CalendarEventBuilder WithAttachment(Attachment attachment)
		{
			_attachment = attachment;
			return this;
		}

		public CalendarEvent Build()
		{
			return new CalendarEvent(_userId, _name, _location, _dateTime, _attachment);
		}
	}
}
