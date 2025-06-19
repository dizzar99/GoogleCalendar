namespace TicketDetailsExtractor.SemanticKernel
{
	public interface ISemanticKernelService
	{
		Task<string> ExtractDetailsFromPromptAsync(string prompt);
	}
}
