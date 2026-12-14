using System.Net;
using System.Text.Json;
using FluentValidation;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.API.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, payload) = MapException(exception);

        if (statusCode >= HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Error no controlado en la solicitud {Path}", context.Request.Path);
        }
        else
        {
            _logger.LogWarning(exception, "Error controlado ({StatusCode}) en {Path}", (int)statusCode, context.Request.Path);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, JsonOptions));
    }

    private (HttpStatusCode StatusCode, object Payload) MapException(Exception exception) =>
        exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                new
                {
                    message = "La solicitud contiene datos inválidos.",
                    errors = validationEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).Distinct().ToArray())
                }),

            DomainException domainEx => (
                HttpStatusCode.BadRequest,
                new { message = domainEx.Message }),

            NotFoundException notFoundEx => (
                HttpStatusCode.NotFound,
                new { message = notFoundEx.Message }),

            ForbiddenException forbiddenEx => (
                HttpStatusCode.Forbidden,
                new { message = forbiddenEx.Message }),

            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                new { message = "No autorizado para realizar esta operación." }),

            _ => (
                HttpStatusCode.InternalServerError,
                new
                {
                    message = "Ocurrió un error interno al procesar la solicitud.",
                    detail = _environment.IsDevelopment() ? exception.Message : null
                })
        };
}
