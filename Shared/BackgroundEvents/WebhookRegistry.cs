namespace Shared.BackgroundEvents
{
	public class WebhookRegistry
	{
		private readonly Dictionary<Guid, string> _webhooks = new Dictionary<Guid, string>();

		public bool TryGetWebhook(Guid id, out string url)
		{
			url = string.Empty;
			if (!_webhooks.ContainsKey(id))
			{
				return false;
			}

			url = _webhooks[id];

			return true;
		}

		public Task SetWebhook(Guid id, string url)
		{
			_webhooks.Add(id, url);
			return Task.CompletedTask;
		}
	}
}
