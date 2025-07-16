namespace TicketDetailsExtractor.AiService.Factory
{
	public class AIChatServiceFactory(IServiceProvider _serviceProvider) : IAIChatServiceFactory
	{
		public IAiChatService GetService(AiChatServiceType serviceType)
		{
			var serviceKey = serviceType.GetServiceKey();
			var chatService = _serviceProvider.GetRequiredKeyedService<IAiChatService>(serviceKey);

			return chatService;
		}
	}
}
