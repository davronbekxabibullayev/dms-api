using Dms.Clinic.Client.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Dms.Clinic.Client.Extensions
{
    public static class ConfigurationExtentions
    {
        public static IServiceCollection AddClinicHttpClient(this IServiceCollection services, Action<ClinicClientOptions> configureOptions = null)
        {
            services.AddSingleton<IValidateOptions<ClinicClientOptions>, ClinicClientOptionsValidator>();

            if (configureOptions == null)
                services.ConfigureOptions<ConfigureClinicClientOptions>();
            else
                services.Configure(configureOptions);

            //services.AddTransient<AuthenticationDelegatingHandler>();
            services.AddHttpClient<IClinicClient, ClinicClient>((provider, client) =>
            {
                var options = provider.GetRequiredService<IOptions<ClinicClientOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseUrl);
            });//.AddHttpMessageHandler<AuthenticationDelegatingHandler>();

            return services;
        }
    }
}
