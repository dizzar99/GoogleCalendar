
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using OllamaSharp;
using Shared;
using TicketDetailsExtractor.SemanticKernel;
using TicketDetailsExtractor.Services;

namespace TicketDetailsExtractor
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			builder.Services.AddControllers();
			builder.Services.AddOpenApi();

			builder.Services.AddScoped<ITicketProcessingService, TicketProcessingService>();
			builder.Services.AddScoped<ISemanticKernelService, SemanticKernelService>();

			builder.Services.AddHttpClient();

			builder.Services.RegisterBackgroundServices();
			builder.Services.Configure<OllamaConfig>(builder.Configuration.GetRequiredSection("OllamaConfig"));

			builder.Services.AddSingleton(sp =>
			{
				var ollamaConfig = sp.GetRequiredService<IOptions<OllamaConfig>>();

				var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
				var httpClient = httpClientFactory.CreateClient();
				httpClient.Timeout = TimeSpan.FromMinutes(5);
				httpClient.BaseAddress = new Uri(ollamaConfig.Value.Url);

				var kernel = Kernel.CreateBuilder();
				var apiClient = new OllamaApiClient(httpClient, ollamaConfig.Value.Model);


#pragma warning disable SKEXP0070 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
				kernel.AddOllamaTextGeneration(apiClient);
#pragma warning restore SKEXP0070 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

				return kernel.Build();
			});


			var app = builder.Build();
			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
				app.UseSwaggerUI(options =>
				{
					options.SwaggerEndpoint("/openapi/v1.json", "v1");
				});
			}

			app.UseHttpsRedirection();
			app.UseAuthorization();

			app.MapControllers();
			app.Run();
		}
	}
}
