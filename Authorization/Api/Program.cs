using Authorization.Application.Authorization.Services;
using Authorization.Application.Services;
using Authorization.Application.Services.Cache;
using Authorization.Application.Services.CSRFToken;
using Authorization.Domain.Interfaces;
using Authorization.Infrastructure;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Shared.ActivityWrapper;

namespace Authorization.Api
{
	public class Program
	{
		public static async Task Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			builder.Services.AddControllers();
			builder.Services.AddOpenApi();
			builder.Services.ConfigureServices(builder.Configuration);
			
			var app = builder.Build();

			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
			}

			app.UseHttpsRedirection();
			app.UseAuthorization();
			app.MapPrometheusScrapingEndpoint();

			app.MapControllers();

			await app.MigrateDb();

			app.Run();
		}
	}

	public static class Extensions
	{
		public static async Task MigrateDb(this WebApplication app)
		{
			using (var scope = app.Services.CreateScope())
			{
				var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
				await context.Database.MigrateAsync();
			}
		}
		public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration)
		{
			services.Configure<Configuration>(configuration.GetSection("Configuration"));

			services.Configure<AuthorizationOptions>(configuration.GetSection("Authorization"));
			services.AddMemoryCache();

			services.AddDataProtection()
				.SetApplicationName("Authorization");

			services.AddSingleton<ICache, Cache>();
			services.AddTransient<ICSRFTokenService, CSRFTokenService>();

			services.AddDbContext<AppDbContext>(options =>
			{
				options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
			});

			services.AddMediatR(c =>
			{
				c.RegisterServicesFromAssembly(typeof(Program).Assembly);
			});

			services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();
			services.AddScoped<IUserRepository, UserRepository>();
			services.AddHttpClient<IOAuthService, OAuthService>();

			services.AddScoped<ApiKeyAttribute>();

			services
				.AddActivitySourceServices(configuration)
				.AddAspMetrics();

			return services;
		}
	}
}
