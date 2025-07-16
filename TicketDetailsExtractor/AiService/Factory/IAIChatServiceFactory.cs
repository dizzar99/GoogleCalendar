using System.Reflection;

namespace TicketDetailsExtractor.AiService.Factory
{
	public interface IAiChatServiceFactory
	{
		IAiChatService GetService(AiChatServiceType serviceType);
	}

	public enum AiChatServiceType
	{
		TicketDetails,
		VoiceMessage
	}

	public static class AiChatServiceTypeExtensions
	{
		private static readonly Dictionary<AiChatServiceType, string> ServiceKeyMap = new()
		{
			{ AiChatServiceType.TicketDetails, TicketAiChatService.ServiceKey},
			{ AiChatServiceType.VoiceMessage, VoiceMessageAiChatService.ServiceKey }
		};

		public static string GetServiceKey(this AiChatServiceType serviceType)
		{
			if (!ServiceKeyMap.TryGetValue(serviceType, out var key))
			{
				throw new ArgumentException($"No service key defined for {serviceType}");
			}

			return key;
		}
	}
}
