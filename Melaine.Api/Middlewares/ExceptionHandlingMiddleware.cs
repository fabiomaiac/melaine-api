using System.Net;
using System.Text.Json;
using Melaine.Api.Responses;
using Melaine.Domain.Exceptions;

namespace Melaine.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IWebHostEnvironment _env;

    public ExceptionHandlingMiddleware(RequestDelegate next, IWebHostEnvironment env)
    {
        _next = next;
        _env = env;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            var status = ex.Code switch
            {
                "NOT_FOUND" => HttpStatusCode.NotFound,
                "CONFLICT" => HttpStatusCode.Conflict,
                "EXTERNAL_SERVICE_ERROR" => HttpStatusCode.ServiceUnavailable,
                _ => HttpStatusCode.BadRequest
            };

            await WriteError(context, status, ex.Code, ex.Message, ex.Details);
        }
        catch (Exception ex)
        {
            var details = _env.IsDevelopment()
                ? new[] { $"{ex.GetType().FullName}: {ex.Message}" }
                : null;

            await WriteError(
                context,
                HttpStatusCode.InternalServerError,
                "INTERNAL_ERROR",
                "Ocorreu um erro inesperado. Tente novamente.",
                details
            );
        }
    }

    private static async Task WriteError(
        HttpContext context,
        HttpStatusCode status,
        string code,
        string message,
        IEnumerable<string>? details = null)
    {
        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/json";

        var payload = ApiResponse<object>.Fail(code, message, details);
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}