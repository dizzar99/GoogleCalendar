using Azure;
using Azure.AI.Inference;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OllamaSharp;
using Shared;
using Shared.ActivityWrapper;
using TicketDetailsExtractor.AiService;
using TicketDetailsExtractor.AiService.Factory;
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

			builder.Services.AddKeyedScoped<IAiChatService, TicketAiChatService>(TicketAiChatService.ServiceKey);
			builder.Services.AddKeyedScoped<IAiChatService, VoiceMessageAiChatService>(VoiceMessageAiChatService.ServiceKey);

			builder.Services.AddTransient<IAiChatServiceFactory, AiChatServiceFactory>();

			builder.Services.AddVoiceConverterService(builder.Configuration);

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
		public static IServiceCollection AddVoiceConverterService(this IServiceCollection services, IConfiguration config)
		{
			var options = config.GetRequiredSection(nameof(VoiceConverterOptions)).Get<VoiceConverterOptions>();

			services.AddHttpClient<VoiceConverterService>(opts =>
			{
				opts.BaseAddress = new Uri(options.Url);
				opts.DefaultRequestHeaders.Add("authorization", options.ApiKey);
			});

			return services;
		}
		public static IServiceCollection AddAiChatClient(this IServiceCollection services, WebApplicationBuilder builder)
		{
			if (builder.Environment.IsDevelopment())
			{
				var ollamaConfig = builder.Configuration.GetRequiredSection("OllamaConfig").Get<OllamaConfig>();

				services.AddSingleton(sp =>
				{
					var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
					var httpClient = httpClientFactory.CreateClient();
					httpClient.Timeout = TimeSpan.FromSeconds(ollamaConfig!.Timeout);
					httpClient.BaseAddress = new Uri(ollamaConfig!.Url);

					IChatClient chatClient = new OllamaApiClient(httpClient, ollamaConfig!.Model);

					return chatClient;
				});
			}
			else
			{
				var azureInferenceConfig = builder.Configuration.GetRequiredSection("AzureAiInferenceConfig").Get<AzureAiInferenceConfig>();

				services.AddSingleton(sp =>
				{
					var endpoint = new Uri(azureInferenceConfig.Url);
					var credential = new AzureKeyCredential(azureInferenceConfig.Token);

					return new ChatCompletionsClient(endpoint, credential)
						.AsIChatClient(azureInferenceConfig.Model);
				});
			}

			

			return services;
		}
	}
}
