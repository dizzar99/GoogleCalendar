using CalendarEventCreator.Client.Application.DomainServices;
using CalendarEventCreator.Client.Application.EventService;
using CalendarEventCreator.Client.Application.ExternalServiceInterfaces;
using CalendarEventCreator.Client.Application.ExternalServiceInterfaces.TicketDetails;
using CalendarEventCreator.Client.Application.UseCases;
using CalendarEventCreator.Client.Domain.Services;
using CalendarEventCreator.Client.ExternalServices.Authorization;
using CalendarEventCreator.Client.ExternalServices.GoogleServices;
using CalendarEventCreator.Client.ExternalServices.TicketDetails;
using CalendarEventCreator.Client.Telegram;
using CalendarEventCreator.Client.Telegram.Handlers.Abstractions;
using CalendarEventCreator.Client.Telegram.Services;
using Shared;
using System.Reflection;

namespace CalendarEventCreator.Client
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.

			builder.Services.AddControllers();
			builder.Services.AddOpenApi();

			var ticketDetailsUrl = builder.Configuration.GetValue<string>("TicketDetailsUrl");
			builder.Services.AddHttpClient<ITicketDetailsClient, TicketDetailsClient>(client =>
			{
				client.BaseAddress = new Uri("https://localhost:7143");
			});

			var authUrl = builder.Configuration.GetValue<string>("AuthorizationUrl");
			builder.Services.AddHttpClient<IAuthorizationClient, AuthorizationClient>(client =>
			{
				client.BaseAddress = new Uri(authUrl);
			});

			builder.Services.AddScoped<IEventService, EventService>();
			builder.Services.AddTransient<UploadUserDocumentUseCase>();
			builder.Services.AddTransient<CreateCalendarEventUseCase>();
			builder.Services.AddTransient<GetEventDetailsFromAttachmentUseCase>();
			builder.Services.AddTransient<IEventManager, EventManager>();
			builder.Services.AddTransient<IFileUploader, GoogleDriveService>();
			builder.Services.AddTransient<ICalendarEventService, GoogleCalendarEventService>();
			builder.Services.AddSingleton(typeof(IStore<,>), typeof(InMemoryStore<,>));

			builder.Services.Configure<TelegramConfig>(builder.Configuration.GetSection("TelegramBot"));

			builder.Services.AddTransient<ITelegramBotClientFactory, TelegramBotClientFactory>();
			builder.Services.AddTransient<ITelegramMessageSender, MessageSender>();
			builder.Services.AddTransient<TelegramService>();
			builder.Services.AddTransient<ITelegramBotDocumentService, TelegramBotDocumentService>();
			builder.Services.AddHostedService<TelegramBackgroundService>();
			builder.Services.RegisterBotHandlers(Assembly.GetExecutingAssembly());

			builder.Services.RegisterBackgroundServices();

			builder.Services.AddMediatR(c =>
			{
				c.RegisterServicesFromAssembly(typeof(Program).Assembly);
			});

			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
			}

			app.UseHttpsRedirection();

			app.UseAuthorization();


			app.MapControllers();

			app.Run();
		}
	}

	public static class Extensions
	{
		public static IServiceCollection RegisterBotHandlers(this IServiceCollection services, Assembly assembly)
		{
			// Get all types from the assembly
			var types = assembly.GetTypes();

			// Find all classes that implement IBotHandler
			var botHandlerTypes = types
				.Where(t => t.IsClass && !t.IsAbstract) // Only non-abstract classes
				.Where(t => typeof(IBotHandler).IsAssignableFrom(t)) // Classes implementing IBotHandler
				.ToList();

			// Register each class as its interface (IBotHandler)
			foreach (var implementation in botHandlerTypes)
			{
				var service = typeof(IBotHandler); // The interface

				// Register the implementation with the interface
				services.AddScoped(service, implementation);
			}

			return services;
		}
	}
}
