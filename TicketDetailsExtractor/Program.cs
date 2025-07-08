using Azure;
using Azure.AI.Inference;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OllamaSharp;
using Shared;
using Shared.ActivityWrapper;
using TicketDetailsExtractor.AiService;
using TicketDetailsExtractor.ExternalServices;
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
			builder.Services.AddScoped<IVoiceMessageProcessingService, VoiceMessageProcessingService>();
			builder.Services.AddScoped<VoiceMessageProcessingService, VoiceMessageProcessingService>();
			//builder.Services.AddScoped<IAITextGenerationService, TextGenerationService>();
			//builder.Services.AddScoped<AudioService>();

			builder.Services.AddKeyedScoped<IAiChatService, TicketAiChatService>(TicketAiChatService.ServiceKey);
			builder.Services.AddKeyedScoped<IAiChatService, VoiceMessageAiChatService>(VoiceMessageAiChatService.ServiceKey);

			builder.Services.AddHttpClient<VoiceConverterService>(opts =>
			{
				opts.BaseAddress = new Uri("https://api.assemblyai.com");
				opts.DefaultRequestHeaders.Add("authorization", "b9e4e0b5484542a9a024a56c3d944f3a");
			});

			builder.Services.AddHttpClient();
			builder.Services.AddAiChatClient(builder);
			builder.Services.RegisterBackgroundServices();

			builder.Services.AddActivitySourceServices(builder.Configuration);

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
				services.Configure<OllamaConfig>(builder.Configuration.GetRequiredSection("OllamaConfig"));

				services.AddSingleton(sp =>
				{
					var ollamaConfig = sp.GetRequiredService<IOptions<OllamaConfig>>();
					var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
					var httpClient = httpClientFactory.CreateClient();
					httpClient.Timeout = TimeSpan.FromSeconds(ollamaConfig.Value.Timeout);
					httpClient.BaseAddress = new Uri(ollamaConfig.Value.Url);

					IChatClient chatClient = new OllamaApiClient(httpClient, ollamaConfig.Value.Model);

					return chatClient;
				});
			}
			else
			{
				services.Configure<AzureAiInferenceConfig>(builder.Configuration.GetRequiredSection("AzureAiInferenceConfig"));

				//services.AddSingleton(sp =>
				//{
				//	var config = sp.GetRequiredService<IOptions<AzureAiInferenceConfig>>();
				//	var endpoint = new Uri(config.Value.Url);
				//	var credential = new AzureKeyCredential(config.Value.Token);

				//	ChatCompletionsClient client = new ChatCompletionsClient(endpoint, credential);

				//	return client;
				//});

				services.AddSingleton(sp =>
				{
					var config = sp.GetRequiredService<IOptions<AzureAiInferenceConfig>>();
					var endpoint = new Uri(config.Value.Url);
					var credential = new AzureKeyCredential(config.Value.Token);

					return new ChatCompletionsClient(endpoint, credential)
						.AsIChatClient(config.Value.Model);
				});
			}

			

			return services;
		}
	}
}
