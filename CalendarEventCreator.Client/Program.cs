using CalendarEventCreator.Client.Application.DomainServices;
using CalendarEventCreator.Client.Application.EventService;
using CalendarEventCreator.Client.Application.ExternalServiceInterfaces;
using CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails;
using CalendarEventCreator.Client.Application.UseCases;
using CalendarEventCreator.Client.Config;
using CalendarEventCreator.Client.Domain.Services;
using CalendarEventCreator.Client.ExternalServices.Authorization;
using CalendarEventCreator.Client.ExternalServices.GoogleServices;
using CalendarEventCreator.Client.ExternalServices.TicketDetails;
using CalendarEventCreator.Client.Telegram;
using CalendarEventCreator.Client.Telegram.Handlers.Abstractions;
using CalendarEventCreator.Client.Telegram.Services;
using Shared;
using Shared.ActivityWrapper;
using System.Reflection;

namespace CalendarEventCreator.Client
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			builder.Services.AddControllers();

			builder.Services
				.AddOpenApi()
				.AddAppUseCases()
				.AddDomainServices()
				.AddExternalServices(builder.Configuration)
				.AddInfrastructureServices()
				.AddTelegramServices(builder.Configuration)
				.RegisterBackgroundServices()
				.AddMediatR(c =>
				{
					c.RegisterServicesFromAssembly(typeof(Program).Assembly);
				});

			builder.Services
				.AddActivitySourceServices(builder.Configuration, opts =>
				{
					opts.HttpClientExcludedPaths = new List<string>
					{
						"api.telegram.org"
					};
				})
				.AddAspMetrics();

			var app = builder.Build();

			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
			}

			app.UseHttpsRedirection();
			app.UseAuthorization();
			app.MapPrometheusScrapingEndpoint();
			app.MapControllers();
			app.Run();
		}
	}

	public static class Extensions
	{

		public static IServiceCollection AddExternalServices(this IServiceCollection services, IConfiguration configuration)
		{
			var ticketDetailsUrl = configuration.GetValue<string>("TicketDetailsUrl");
			services.AddHttpClient<ITicketDetailsClient, TicketDetailsClient>(client =>
			{
				client.BaseAddress = new Uri(ticketDetailsUrl!);
			});

			var authConfig = configuration.GetRequiredSection("AuthorizationOptions").Get<AuthorizationOptions>()!;
			services.AddHttpClient<IAuthorizationClient, AuthorizationClient>(client =>
			{
				client.BaseAddress = new Uri(authConfig!.Url);
				client.DefaultRequestHeaders.Add("X-Api-Key", authConfig!.ApiKey);
			});


			services
				.AddTransient<IFileUploader, GoogleDriveService>()
				.AddTransient<ICalendarEventService, GoogleCalendarEventService>();

			return services;
		}
		public static IServiceCollection AddTelegramServices(this IServiceCollection services, IConfiguration configuration)
		{
			services.Configure<TelegramConfig>(configuration.GetRequiredSection("TelegramBot"));

			services
				.AddTransient<ITelegramBotClientFactory, TelegramBotClientFactory>()
				.AddTransient<ITelegramMessageSender, MessageSender>()
				.AddTransient<TelegramService>()
				.AddTransient<ITelegramBotDocumentService, TelegramBotDocumentService>()
				.AddTransient<TelegramBotVoiceService>();

			services.AddHostedService<TelegramBackgroundService>();

			services.RegisterBotHandlers(Assembly.GetExecutingAssembly());

			return services;
		}

		public static IServiceCollection AddAppUseCases(this IServiceCollection services)
		{
			services
				.AddTransient<UploadUserDocumentUseCase>()
				.AddTransient<CreateCalendarEventUseCase>()
				.AddTransient<GetEventDetailsFromAttachmentUseCase>()
				.AddTransient<GetEventDetailsFromVoiceMessageUseCase>();

			return services;
		}

		public static IServiceCollection AddDomainServices(this IServiceCollection services)
		{
			services
				.AddTransient<IEventManager, EventManager>()
				.AddTransient<IEventService, EventService>();

			return services;
		}

		public static IServiceCollection RegisterBotHandlers(this IServiceCollection services, Assembly assembly)
		{
			var types = assembly.GetTypes();

			var botHandlerTypes = types
				.Where(t => t.IsClass && !t.IsAbstract)
				.Where(t => typeof(IBotHandler).IsAssignableFrom(t))
				.ToList();

			foreach (var implementation in botHandlerTypes)
			{
				var service = typeof(IBotHandler);

				services.AddScoped(service, implementation);
			}

			return services;
		}

		public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
		{
			services.AddSingleton(typeof(IStore<,>), typeof(InMemoryStore<,>));

			return services;
		}
	}
}
