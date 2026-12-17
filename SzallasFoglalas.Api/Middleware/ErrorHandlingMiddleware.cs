using SzallasFoglalas.Api.Exceptions;

namespace SzallasFoglalas.Api.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
            catch (NotFoundException ex)
            {
                await WriteError(context, StatusCodes.Status404NotFound, ex.Message);
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning("Ütközés: {Message}", ex.Message);
                await WriteError(context, StatusCodes.Status409Conflict, ex.Message);
            }
            catch (BusinessRuleException ex)
            {
                _logger.LogWarning("Szabálysértés: {Message}", ex.Message);
                await WriteError(context, StatusCodes.Status422UnprocessableEntity, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Váratlan hiba történt.");
                await WriteError(context, StatusCodes.Status500InternalServerError, "Váratlan hiba történt a szerveren.");
            }
        }

        private static async Task WriteError(HttpContext context, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(new { status = statusCode, message = message });
        }
    }
}
