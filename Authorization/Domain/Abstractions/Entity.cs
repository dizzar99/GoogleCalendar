using MediatR;

namespace Authorization.Domain.Abstractions
{
	public class Entity
	{
		private List<INotification> _domainEvents;
		public string Id { get; protected set; }

		public IReadOnlyCollection<INotification> DomainEvents => _domainEvents.AsReadOnly();

		public Entity(string id)
		{
			Id = id;
			_domainEvents = new List<INotification>();
		}

		public void AddDomainEvent(INotification eventItem)
		{
			_domainEvents.Add(eventItem);
		}

		public void RemoveDomainEvent(INotification eventItem)
		{
			_domainEvents?.Remove(eventItem);
		}

		public void ClearDomainEvents()
		{
			_domainEvents?.Clear();
		}
	}
}
