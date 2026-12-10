
using Catalog.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Exceptions;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            NotFoundException =>
                (404, "Recurso no encontrado"),

            ConflictException =>
                (409, "Conflicto de datos"),

            ArgumentException =>
                (400, "Solicitud inválida"),

            _ =>
                (500, "Error interno del servidor")
        };

        if (statusCode == 500)
        {
            logger.LogError(
                exception,
                "Error inesperado. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
        }

        httpContext.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode == 500
                ? "Ocurrió un error inesperado."
                : exception.Message,
            Instance = httpContext.Request.Path.Value
        };

        problem.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        var written =
            await problemDetailsService.TryWriteAsync(
                new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    ProblemDetails = problem
                });

        if (!written)
        {
            await httpContext.Response.WriteAsJsonAsync(
                problem,
                cancellationToken);
        }

        return true;
    }
}