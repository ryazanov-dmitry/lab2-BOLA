using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using WebApi.Services;

public class JwtLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly InMemoryLoggingService _loggingService;

    public JwtLoggingMiddleware(RequestDelegate next, InMemoryLoggingService loggingService)
    {
        _next = next;
        _loggingService = loggingService;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);

        if (context.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "unknown";
            _loggingService.AddLog($"User '{userId}' accessed '{context.Request.Path}'. JWT: {authHeader}");
        }
    }
}
