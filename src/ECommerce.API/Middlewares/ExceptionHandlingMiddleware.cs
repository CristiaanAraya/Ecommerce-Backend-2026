using ECommerce.Application.Exceptions;
using System.Net;
using System.Text.Json;

namespace ECommerce.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new { message = "An error occurred", details = exception.Message };

        switch (exception)
        {
            case NotFoundException nfe:
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                response = new { message = "Not Found", details = nfe.Message };
                break;
            case BadRequestException bre:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response = new { message = "Bad Request", details = bre.Message };
                break;
            default:
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                response = new { message = "Internal Server Error", details = "An unexpected error occurred" };
                break;
        }

        return context.Response.WriteAsJsonAsync(response);
    }
}
