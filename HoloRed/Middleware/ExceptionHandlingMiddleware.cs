using System.Net;
using System.Text.Json;

namespace HoloRed.Middleware
{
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
            catch (ArgumentException ex)
            {
                await WriteError(context, HttpStatusCode.BadRequest, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Dependencia externa no disponible");
                await WriteError(context, HttpStatusCode.ServiceUnavailable, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error no controlado");
                await WriteError(context, HttpStatusCode.InternalServerError, "Error interno del servidor.");
            }
        }

        private static Task WriteError(HttpContext ctx, HttpStatusCode code, string error)
        {
            ctx.Response.ContentType = "application/json";
            ctx.Response.StatusCode = (int)code;
            return ctx.Response.WriteAsync(JsonSerializer.Serialize(new { error }));
        }
    }
}
