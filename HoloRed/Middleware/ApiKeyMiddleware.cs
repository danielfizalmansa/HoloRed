using System.Net;

namespace HoloRed.Middleware
{
    public class ApiKeyMiddleware
    {
        private const string HeaderName = "X-Api-Key";
        private readonly RequestDelegate _next;
        private readonly string? _apiKey;

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _apiKey = config["Security:ApiKey"];
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Sin clave configurada, la API queda abierta (útil en dev); en prod se exige.
            if (string.IsNullOrEmpty(_apiKey))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(HeaderName, out var provided) ||
                !string.Equals(provided.ToString(), _apiKey, StringComparison.Ordinal))
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync("API key inválida o ausente.");
                return;
            }

            await _next(context);
        }
    }
}
