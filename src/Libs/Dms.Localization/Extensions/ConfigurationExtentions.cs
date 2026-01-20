using Dms.Localization.Abstractions;
using Dms.Localization.Options;
using Dms.Localization.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace Dms.Localization.Extensions
{
    public static class ConfigurationExtensions
    {
        public static IServiceCollection AddDmsCoreLocalization(this IServiceCollection services, Action<LocalizationOptions> options)
        {
            services.AddLocalization(options =>
            {
                options.ResourcesPath = "Resources";
            });

            LocalizationOptions localizationOptions = new LocalizationOptions();
            services.AddSingleton(localizationOptions);
            options?.Invoke(localizationOptions);
            services.AddScoped<ILanguageResolver, HttpHeaderLanguageResolver>();
            services.AddScoped<ILocalizer, Localizer>();
            services.Configure(delegate (RequestLocalizationOptions requestOptions)
            {
                List<CultureInfo> list = localizationOptions.SupportedLanguages.Select((string i) => new CultureInfo(i)).ToList();
                requestOptions.DefaultRequestCulture = new RequestCulture("ru", "ru");
                requestOptions.SupportedCultures = list;
                requestOptions.SupportedUICultures = list;
                requestOptions.RequestCultureProviders.Clear();
                requestOptions.RequestCultureProviders.Insert(0, new AcceptLanguageHeaderRequestCultureProvider());
                requestOptions.RequestCultureProviders.Insert(1, new QueryStringRequestCultureProvider());
            });
            return services;
        }

        public static IServiceCollection AddDmsLocalization(this IServiceCollection services, IConfiguration config)
        {
            services.AddDmsCoreLocalization(options =>
            {
                options.SupportedLanguages = config.GetSection("SupportedCultures").Get<string[]>();
                options.ResosurceSource = typeof(Resource);
            });

            return services;
        }
    }
}
