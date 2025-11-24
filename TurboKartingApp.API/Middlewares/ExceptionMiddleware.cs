using System.Net;
using TurboKartingApp.Dtos;

namespace TurboKartingApp.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger
    )
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context
    )
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleGeneralExceptionAsync(context, ex);
        }
    }

    private Task HandleGeneralExceptionAsync(
        HttpContext context,
        Exception exception
    )
    {
        // Log error.
        _logger.LogError
        (
            "Internal Error occurred with the following: {ExceptionTrace}",
            exception
        );

        // Write the response details.
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        ExceptionDetailsDto exceptionDetailsDto = new ExceptionDetailsDto
        {
            StatusCode = context.Response.StatusCode,
            ExceptionMessage = exception.Message
        };

        return context.Response.WriteAsync(exceptionDetailsDto.ToString());
    }
}