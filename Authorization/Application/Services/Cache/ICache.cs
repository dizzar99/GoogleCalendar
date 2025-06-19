namespace Authorization.Application.Services.Cache
{
	public interface ICache
	{
		void Set<T>(string key, T value, TimeSpan expiration);
		T Get<T>(string key);
		void Remove(string key);
	}
}
