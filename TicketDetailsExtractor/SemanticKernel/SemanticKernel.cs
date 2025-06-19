using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.TextGeneration;

namespace TicketDetailsExtractor.SemanticKernel
{
	public class SemanticKernelService : ISemanticKernelService
	{
		private readonly Kernel _kernel;

		public SemanticKernelService(Kernel kernel)
		{
			_kernel = kernel;
		}

		public async Task<string> ExtractDetailsFromPromptAsync(string prompt)
		{
			var completionResult = await _kernel.GetRequiredService<ITextGenerationService>().GetTextContentAsync(prompt);

			return completionResult.Text;
		}
	}
}
