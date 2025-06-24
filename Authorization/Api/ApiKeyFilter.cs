using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Authorization.Api
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class ApiKeyAttribute : Attribute, IAsyncActionFilter
	{
		private const string ApiKeyHeaderName = "X-Api-Key";

		private readonly Configuration _config;

		public ApiKeyAttribute(IOptions<Configuration> config)
		{
			_config = config.Value;
		}

		public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
		{
			if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
			{
				context.Result = new ContentResult
				{
					StatusCode = 401, 
					Content = "API Key is missing."
				};
				return;
			}

			if (!_config.ApiKey.Equals(extractedApiKey))
			{
				context.Result = new ContentResult
				{
					StatusCode = 403,
					Content = "Invalid API Key."
				};
				return;
			}

			await next();
		}
	}
}
