using Dms.Core.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace Dms.Core.Middlewares
{
    public class GlobalMiddlewareErrorHander
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalMiddlewareErrorHander> _logger;

        public GlobalMiddlewareErrorHander(RequestDelegate next, ILogger<GlobalMiddlewareErrorHander> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
            }
            catch (Exception ex)
            {
                var response = context.Response;
                response.ContentType = "application/json";
                response.StatusCode = GetStatusCode(ex);

                var errorResponse = new
                {
                    message = ex.Message,
                    status = response.StatusCode
                };

                var errorJson = JsonSerializer.Serialize(errorResponse);

                await response.WriteAsync(errorJson);

                _logger.LogError(ex, "Internal server error");
            }
        }

        private static int GetStatusCode(Exception exception)
        {
            return exception switch
            {
                AlreadyExistException => (int)HttpStatusCode.BadRequest,
                NotFoundException => (int)HttpStatusCode.NotFound,
                AccessDeniedException => (int)HttpStatusCode.Forbidden,
                ApplicationException => (int)HttpStatusCode.BadRequest,
                _ => (int)HttpStatusCode.InternalServerError,
            };
        }
    }
}
