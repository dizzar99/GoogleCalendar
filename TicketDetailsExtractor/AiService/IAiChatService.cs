namespace TicketDetailsExtractor.AiService
{
	public interface IAiChatService
	{
		Task<T> GetLLMResponse<T>(string input);
	}
}
