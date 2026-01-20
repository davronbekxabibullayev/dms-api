using Dms.Payment.Infrastructure.Persistance;
using Npgsql;
using Polly;
using Polly.Retry;
using System.Text.Json;

namespace Dms.Payment.Api.Infrastructure
{
    public class PaymentDbContextSeed
    {
        public async Task SeedAsync(PaymentDbContext context, IWebHostEnvironment env, IServiceProvider services,
            ILogger<PaymentDbContextSeed> logger)
        {
            var policy = CreatePolicy(logger, nameof(PaymentDbContextSeed));

            await policy.ExecuteAsync(async () =>
            {
                var contentRootPath = env.ContentRootPath;

                using (context)
                {
                    // TODO SEED DATA
                }
            });
        }

        private IList<TModel> getDeserializedModel<TModel>(string jsonFilePath, ILogger<PaymentDbContextSeed> log)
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


        private AsyncRetryPolicy CreatePolicy(ILogger<PaymentDbContextSeed> logger, string prefix, int retries = 3)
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
