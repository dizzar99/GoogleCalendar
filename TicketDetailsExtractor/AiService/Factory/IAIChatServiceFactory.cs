using System.Reflection;

namespace TicketDetailsExtractor.AiService.Factory
{
	public interface IAIChatServiceFactory
	{
		IAiChatService GetService(AiChatServiceType serviceType);
	}

	public enum AiChatServiceType
	{
		[ServiceKey(TicketAiChatService.ServiceKey)]
		TicketDetails,
		[ServiceKey(VoiceMessageAiChatService.ServiceKey)]
		VoiceMessage
	}

	[AttributeUsage(AttributeTargets.Field)]
	public class ServiceKeyAttribute : Attribute
	{
		public string Key { get; }

		public ServiceKeyAttribute(string key)
		{
			Key = key;
		}
	}

	public static class AiChatServiceTypeExtensions
	{
		public static string GetServiceKey(this AiChatServiceType serviceType)
		{
			var memberInfo = serviceType.GetType().GetMember(serviceType.ToString()).FirstOrDefault();
			var attribute = memberInfo?.GetCustomAttribute<ServiceKeyAttribute>();
			return attribute?.Key ?? throw new ArgumentException($"No service key defined for {serviceType}");
		}
	}
}
