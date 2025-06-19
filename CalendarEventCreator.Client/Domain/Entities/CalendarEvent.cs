using CalendarEventCreator.Client.Domain.Events;
using MediatR;

namespace CalendarEventCreator.Client.Domain.Entities
{
	public class CalendarEvent
	{
		private readonly long _userId;
		private readonly string _name;
		private readonly string _location;
		private readonly DateTime _dateTime;
		private readonly Attachment _attachment;
		private readonly IList<INotification> _events = new List<INotification>();

		private CalendarEvent()
		{
			_events.Add(new DomainEventCreatedEvent(this));
		}

		public CalendarEvent(long id, string name, string location, DateTime dateTime, Attachment attachment) : this()
		{
			_attachment = attachment;
			_userId = id;
			_name = name;
			_location = location;
			_dateTime = dateTime;
		}

		public long UserId => _userId;
		public string Name => _name;
		public string Location => _location;
		public DateTime DateTime => _dateTime;
		public Attachment Attachment => _attachment;

		public IReadOnlyList<INotification> DomainEvents => _events.AsReadOnly();

		public void ClearDomainEvents()
		{
			_events.Clear();
		}
	}
}
