using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Domain.Exceptions;

namespace UnitConversion.Api.Middleware;

public sealed class GlobalExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var problem = exception switch
        {
            ValidationException validationException => CreateValidationProblem(context, validationException),
            ConversionException conversionException => CreateProblem(
                context,
                StatusCodes.Status400BadRequest,
                "Invalid conversion request",
                conversionException.Message),
            BadHttpRequestException badHttpRequestException => CreateProblem(
                context,
                StatusCodes.Status400BadRequest,
                "Malformed request",
                badHttpRequestException.Message),
            JsonException jsonException => CreateProblem(
                context,
                StatusCodes.Status400BadRequest,
                "Malformed JSON payload",
                jsonException.Message),
            _ => CreateProblem(
                context,
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred",
                "The request could not be completed.")
        };

        if (problem.Status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for {Path}.", context.Request.Path);
        }
        else
        {
            logger.LogWarning(exception, "Request failed validation for {Path}.", context.Request.Path);
        }

        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem);
    }

    private static ValidationProblemDetails CreateValidationProblem(
        HttpContext context,
        ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray());

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation failed",
            Detail = "One or more validation errors occurred.",
            Instance = context.Request.Path
        };
    }

    private static ProblemDetails CreateProblem(
        HttpContext context,
        int statusCode,
        string title,
        string detail) =>
        new()
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };
}
