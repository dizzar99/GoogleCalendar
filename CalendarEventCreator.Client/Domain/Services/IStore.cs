namespace CalendarEventCreator.Client.Domain.Services
{
	public interface IStore<TId, TItem> where TId : notnull
	{
		TItem Get(TId id);
		void Set(TId id, TItem item);
	}
}
