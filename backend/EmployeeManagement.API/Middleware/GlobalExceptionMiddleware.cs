using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
       catch (Exception exception)
{
    _logger.LogError(
        exception,
        "An unhandled exception occurred while processing the request.");

    if (context.Response.HasStarted)
    {
        _logger.LogWarning(
            "The response has already started. The exception middleware cannot modify the response.");

        throw;
    }

    await HandleExceptionAsync(context, exception);
}
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        context.Response.ContentType = "application/json";

        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

    var response = new ProblemDetails
    {
    Status = context.Response.StatusCode,
    Title = "An unexpected error occurred.",
    Detail = "The server encountered an unexpected error.",
    Instance = context.Request.Path
    };

response.Extensions["traceId"] = context.TraceIdentifier;
        var jsonResponse = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(jsonResponse);
    }
}