namespace AdventureWorks.Enterprise.Api.Middleware
{
    /// <summary>
    /// Middleware for API Key authentication
    /// </summary>
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ApiKeyMiddleware> _logger;
        private const string ApiKeyHeaderName = "X-API-Key";

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<ApiKeyMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip API Key validation for Swagger endpoints and health checks
            if (context.Request.Path.StartsWithSegments("/swagger") ||
                context.Request.Path.StartsWithSegments("/health") ||
                context.Request.Method == "OPTIONS")
            {
                await _next(context);
                return;
            }

            try
            {
                if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
                {
                    _logger.LogWarning("API Key missing from request headers");
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("API Key is missing");
                    return;
                }

                var apiKey = _configuration.GetValue<string>("ApiSettings:ApiKey");

                if (string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogError("API Key not configured in settings");
                    context.Response.StatusCode = 500;
                    await context.Response.WriteAsync("API Key configuration error");
                    return;
                }

                if (!apiKey.Equals(extractedApiKey))
                {
                    _logger.LogWarning("Invalid API Key provided: {ApiKey}", extractedApiKey);
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Unauthorized client");
                    return;
                }

                _logger.LogInformation("API Key validation successful");
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in API Key middleware");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Internal server error");
            }
        }
    }

    /// <summary>
    /// Extension method to register API Key middleware
    /// </summary>
    public static class ApiKeyMiddlewareExtensions
    {
        public static IApplicationBuilder UseApiKeyAuthentication(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ApiKeyMiddleware>();
        }
    }
}