using CalendarEventCreator.Client.Domain.Services;

namespace CalendarEventCreator.Client.Application.DomainServices
{
	public class InMemoryStore<TId, TItem> : IStore<TId, TItem> where TId : notnull
	{
		private readonly Dictionary<TId, TItem> _items = new Dictionary<TId, TItem>();

		public TItem Get(TId id)
		{
			if (_items.ContainsKey(id))
			{
				return _items[id];
			}

			return default;
		}

		public void Set(TId id, TItem item)
		{
			_items[id] = item;
		}
	}
}
