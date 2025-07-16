namespace TicketDetailsExtractor.AiService.Factory
{
	public class AiChatServiceFactory(IServiceProvider _serviceProvider) : IAiChatServiceFactory
	{
		public IAiChatService GetService(AiChatServiceType serviceType)
		{
			var serviceKey = serviceType.GetServiceKey();
			var chatService = _serviceProvider.GetRequiredKeyedService<IAiChatService>(serviceKey);

			return chatService;
		}
	}
}
