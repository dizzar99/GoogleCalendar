namespace TicketDetailsExtractor.AiService
{
	public interface IAITextGenerationService
	{
		Task<string> ExtractDetailsFromPromptAsync(string prompt);
	}
}
