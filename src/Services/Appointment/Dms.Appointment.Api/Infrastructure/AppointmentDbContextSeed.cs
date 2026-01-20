using Dms.Appointment.Infrastracture.Persistance.EntityFramework;
using Npgsql;
using Polly;
using Polly.Retry;
using System.Text.Json;

namespace Dms.Appointment.Api.Infrastructure
{
    public class AppointmentDbContextSeed
    {
        public async Task SeedAsync(AppointmentDbContext context, IWebHostEnvironment env, IServiceProvider services,
            ILogger<AppointmentDbContextSeed> logger)
        {
            var policy = CreatePolicy(logger, nameof(AppointmentDbContextSeed));

            await policy.ExecuteAsync(async () =>
            {
                var contentRootPath = env.ContentRootPath;

                using (context)
                {
                    // TODO SEED DATA
                }
            });
        }

        private IList<TModel> getDeserializedModel<TModel>(string jsonFilePath, ILogger<AppointmentDbContextSeed> log)
        {
            try
            {
                using var stream = File.OpenRead(jsonFilePath);
                var models = JsonSerializer.Deserialize<IList<TModel>>(stream, new JsonSerializerOptions
                {
                    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString,
                });
                return models;
            }
            catch (Exception ex)
            {
                if (log != null)
                    log.LogError(ex, "An error occurred on seed data serialization.");
                return null;
            }
        }


        private AsyncRetryPolicy CreatePolicy(ILogger<AppointmentDbContextSeed> logger, string prefix, int retries = 3)
        {
            return Policy.Handle<NpgsqlException>().WaitAndRetryAsync(retryCount: retries,
                sleepDurationProvider: retry => TimeSpan.FromSeconds(5),
                onRetry: (exception, timeSpan, retry, ctx) =>
                {
                    logger.LogWarning(exception,
                        "[{prefix}] Exception {ExceptionType} with message {Message} detected on attempt {retry} of {retries}",
                        prefix, exception.GetType().Name, exception.Message, retry, retries);
                });
        }
    }
}
