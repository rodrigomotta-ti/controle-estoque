using FluentValidation;
using StockManager.Api.Extensions;
using StockManager.Domain.Exceptions;

namespace StockManager.Api.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException exception)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                message = "Falha de validação.",
                errors = exception.Errors.ToDictionary()
            });
        }
        catch (DomainException exception)
        {
            logger.LogWarning(exception, "Erro de domínio tratado");
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { message = exception.Message });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Erro não tratado");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                message = "Ocorreu um erro interno inesperado."
            });
        }
    }
}
