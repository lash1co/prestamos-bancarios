using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrestamosBancarios.Application.Common;
using PrestamosBancarios.Domain.Exceptions;

namespace PrestamosBancariosBackend.Middleware;

public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (Exception ex)
        {
            var (status, code, message) = ex switch
            {
                AppException app => (app.StatusCode, app.Code, app.Message),
                DomainException domain => (400, "business_rule", domain.Message),
                DbUpdateConcurrencyException => (409, "concurrency_conflict", "La solicitud fue modificada. Actualice e intente de nuevo."),
                FormatException => (400, "invalid_row_version", "La versión enviada no es válida."),
                _ => (500, "internal_error", "Ocurrió un error inesperado.")
            };
            if (status == 500) logger.LogError(ex, "Unhandled error. TraceId: {TraceId}", context.TraceIdentifier);
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = status, Title = message, Type = $"https://httpstatuses.com/{status}",
                Extensions = { ["code"] = code, ["traceId"] = context.TraceIdentifier }
            });
        }
    }
}
