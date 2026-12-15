
using Inventory.Application.Exceptions;
using Inventory.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Exceptions;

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
        var (status, title) = exception switch
        {
            InsufficientStockException =>
                (409, "Inventario insuficiente"),

            InventoryConflictException =>
                (409, "Conflicto de inventario"),

            PersistenceConflictException =>
                (409, "Conflicto de persistencia"),

            NotFoundException =>
                (404, "Recurso no encontrado"),

            ArgumentException =>
                (400, "Solicitud inválida"),

            _ =>
                (500, "Error interno del servidor")
        };

        if (status == 500)
        {
            logger.LogError(
                exception,
                "Error inesperado. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
        }

        httpContext.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = status == 500
                ? "Ocurrió un error inesperado."
                : exception.Message,
            Instance = httpContext.Request.Path.Value
        };

        problem.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        if (exception is InsufficientStockException stock)
        {
            problem.Extensions["requestedQuantity"] =
                stock.Requested;

            problem.Extensions["availableQuantity"] =
                stock.Available;
        }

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