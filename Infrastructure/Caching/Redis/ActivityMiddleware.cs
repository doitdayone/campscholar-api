using Core.Caching;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Caching.Redis
{
    public class ActivityMiddleware
    {
        private readonly ILogger<ActivityMiddleware> _logger;
        private readonly RequestDelegate _next;
        public ActivityMiddleware(RequestDelegate next, ILogger<ActivityMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context, IUserActivityLogger logger)
        {
            _logger.LogInformation("🔥 Middleware User Active Run");

            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userId = context.User.FindFirst("USER_ID")?.Value;
                _logger.LogInformation("✅ Authenticated: {UserId}", userId);

                if (Guid.TryParse(userId, out var guid))
                {
                    _logger.LogInformation("📝 Logging activity for user: {UserGuid}", guid);
                    await logger.LogActivityAsync(guid);
                }
            }

            await _next(context);
        }
    }
}
