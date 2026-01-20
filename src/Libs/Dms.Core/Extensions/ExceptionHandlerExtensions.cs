using Dms.Core.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace Dms.Core.Extensions
{
    public static class ExceptionHandlerExtensions
    {
        public static IApplicationBuilder UseDmsExceptionHandler(this WebApplication app)
        {
            var loggerFactory = app.Services.GetService(typeof(ILoggerFactory)) as ILoggerFactory;
            var logger = loggerFactory.CreateLogger("ExceptionHandler");

            app.UseExceptionHandler(
                appError =>
                {
                    appError.Run(
                        async context =>
                        {
                            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                            context.Response.ContentType = "application/json";
                            var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                            if (contextFeature != null)
                            {
                                context.Response.StatusCode = GetStatusCode(contextFeature);

                                var errorMessage = contextFeature.Error.Message;
                                var errorResponse = new
                                {
                                    status = context.Response.StatusCode,
                                    error = new
                                    {
                                        message = errorMessage
                                    }
                                };

                                var errorJson = JsonSerializer.Serialize(errorResponse);
                                await context.Response.WriteAsync(errorJson).ConfigureAwait(false);

                                logger.LogError(contextFeature.Error, errorMessage);
                            }
                        });
                });

            return app;
        }

        private static int GetStatusCode(IExceptionHandlerFeature contextFeature)
        {
            return contextFeature.Error switch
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
