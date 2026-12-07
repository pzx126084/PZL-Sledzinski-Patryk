using System.Diagnostics;
using DemoApp.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        var (statusCode, title, detail, errorCode) = exception switch
        {
            AppException appEx => (appEx.StatusCode, "Błąd żądania lub reguły biznesowej", appEx.Message, appEx.ErrorCode),
            ArgumentException argEx => (StatusCodes.Status400BadRequest, "Nieprawidłowe dane", argEx.Message, "VALIDATION_ERROR"),
            _ => (StatusCodes.Status500InternalServerError, "Błąd wewnętrzny serwera", "Wystąpił nieoczekiwany błąd serwera.", "INTERNAL_SERVER_ERROR")
        };

        if (statusCode >= 500)
        {
            _logger.LogError(exception,
                "Nieobsłużony wyjątek serwera. ErrorCode: {ErrorCode}, Path: {Path}, TraceId: {TraceId}",
                errorCode, httpContext.Request.Path, traceId);
        }
        else
        {
            _logger.LogWarning(
                "Kontrolowany błąd żądania. Status: {StatusCode}, ErrorCode: {ErrorCode}, Message: {Message}, Path: {Path}, TraceId: {TraceId}",
                statusCode, errorCode, detail, httpContext.Request.Path, traceId);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["errorCode"] = errorCode;
        problemDetails.Extensions["traceId"] = traceId;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
