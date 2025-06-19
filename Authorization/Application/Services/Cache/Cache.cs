
using Microsoft.Extensions.Caching.Memory;

namespace Authorization.Application.Services.Cache
{
	public class Cache(IMemoryCache _cache) : ICache
	{
		public void Set<T>(string key, T value, TimeSpan expiration)
		{
			if (string.IsNullOrEmpty(key))
				throw new ArgumentNullException(nameof(key));

			_cache.Set(key, value, expiration);
		}

		public T Get<T>(string key)
		{
			if (string.IsNullOrEmpty(key))
				throw new ArgumentNullException(nameof(key));

			if (_cache.TryGetValue(key, out T value))
			{
				return value!;
			}

			throw new ArgumentException("key not found");
		}

		public void Remove(string key)
		{
			if (string.IsNullOrEmpty(key))
				throw new ArgumentNullException(nameof(key));

			_cache.Remove(key);
		}
	}
}
