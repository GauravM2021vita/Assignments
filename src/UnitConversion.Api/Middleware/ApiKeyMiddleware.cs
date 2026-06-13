using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using UnitConversion.Api.Options;

namespace UnitConversion.Api.Middleware;

public sealed class ApiKeyMiddleware(
    RequestDelegate next,
    IOptions<ApiKeyOptions> options,
    ILogger<ApiKeyMiddleware> logger)
{
    private static readonly PathString SwaggerPath = new("/swagger");

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments(SwaggerPath))
        {
            await next(context);
            return;
        }

        var configuredKey = options.Value.Key;
        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            logger.LogError("API key authentication is enabled but no API key is configured.");
            await WriteUnauthorizedAsync(context, "API key is not configured.");
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyOptions.HeaderName, out var providedKey) ||
            !string.Equals(providedKey, configuredKey, StringComparison.Ordinal))
        {
            logger.LogWarning("Unauthorized request rejected for path {Path}.", context.Request.Path);
            await WriteUnauthorizedAsync(context, "A valid API key is required.");
            return;
        }

        await next(context);
    }

    private static async Task WriteUnauthorizedAsync(HttpContext context, string detail)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "Unauthorized",
            Detail = detail,
            Instance = context.Request.Path
        };

        await JsonSerializer.SerializeAsync(context.Response.Body, problem);
    }
}

