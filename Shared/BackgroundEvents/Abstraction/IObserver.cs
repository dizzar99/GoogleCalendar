namespace Shared.BackgroundEvents.Abstraction
{
	public interface IObserver<T>
	{
		Task Handle(T value);
	}
}
