namespace Shared.BackgroundEvents.Abstraction
{
	public interface ISubject<T>
	{
		Task Publish(T state);
	}
}
