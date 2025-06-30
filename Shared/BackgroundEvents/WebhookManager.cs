using Shared.BackgroundProcessing.Results;
using System.Net.Http.Json;
using System.Text.Json;

namespace Shared.BackgroundEvents
{
	internal class WebhookManager : Abstraction.IObserver<TaskResult>
	{
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly WebhookRegistry _webhookRegistry;

		public WebhookManager(IHttpClientFactory httpClientFactory, WebhookRegistry webhookRegistry)
		{
			_httpClientFactory = httpClientFactory;
			_webhookRegistry = webhookRegistry;
		}

		public async Task Handle(TaskResult e)
		{
			if (_webhookRegistry.TryGetWebhook(e.Id, out var webhook))
			{
				var httpClient = _httpClientFactory.CreateClient();
				var json = JsonSerializer.Serialize((dynamic)e);

				var response = await httpClient.PostAsJsonAsync(webhook, (string)json);
			}
		}
	}
}
