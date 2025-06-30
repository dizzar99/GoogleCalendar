using Shared.BackgroundEvents.Abstraction;
using System.Threading.Channels;

namespace Shared.BackgroundEvents
{
	public class EventPublisher<T> : ISubject<T>
	{
		private readonly Channel<T> _eventQueue = Channel.CreateUnbounded<T>();

		public async Task Publish(T eventData)
		{
			await _eventQueue.Writer.WriteAsync(eventData);
		}

		internal async Task<T> DequeueAsync(CancellationToken cancellationToken)
		{
			return await _eventQueue.Reader.ReadAsync(cancellationToken);
		}
	}
}
