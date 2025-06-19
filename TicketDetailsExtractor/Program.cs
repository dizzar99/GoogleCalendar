
using Azure;
using Azure.AI.Inference;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OllamaSharp;
using Shared;
using TicketDetailsExtractor.AiService;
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
			builder.Services.AddScoped<IAITextGenerationService, TextGenerationService>();

			builder.Services.AddHttpClient();
			builder.Services.AddAiChatClient(builder);
			builder.Services.RegisterBackgroundServices();
			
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

	public static class Extension
	{
		public static IServiceCollection AddAiChatClient(this IServiceCollection services, WebApplicationBuilder builder)
		{
			if (builder.Environment.IsDevelopment())
			{
				builder.Services.Configure<OllamaConfig>(builder.Configuration.GetRequiredSection("OllamaConfig"));

				builder.Services.AddSingleton(sp =>
				{
					var ollamaConfig = sp.GetRequiredService<IOptions<OllamaConfig>>();
					var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
					var httpClient = httpClientFactory.CreateClient();
					httpClient.Timeout = TimeSpan.FromMinutes(5);
					httpClient.BaseAddress = new Uri(ollamaConfig.Value.Url);

					IChatClient chatClient = new OllamaApiClient(httpClient, ollamaConfig.Value.Model);

					return chatClient;
				});
			}
			else
			{
				builder.Services.Configure<GithubModelsConfig>(builder.Configuration.GetRequiredSection("GithubModelsConfig"));

				builder.Services.AddSingleton(sp =>
				{
					var config = sp.GetRequiredService<IOptions<GithubModelsConfig>>();
					var endpoint = new Uri(config.Value.Url);
					var credential = new AzureKeyCredential(config.Value.Token);

					var client = new ChatCompletionsClient(endpoint, credential)
						.AsIChatClient(config.Value.Model);

					return client;
				});
			}

			return services;
		}
	}
}
