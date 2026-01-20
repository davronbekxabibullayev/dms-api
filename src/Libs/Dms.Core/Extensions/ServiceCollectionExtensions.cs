using Dms.Core.Services;
using Dms.Localization.Extensions;
using IdentityServer4.AccessTokenValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dms.Core.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddDmsCore(this IServiceCollection services, IConfiguration config)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IUserResolver, UserResolver>();
            services.AddScoped<IWorkContext, WorkContext>();
            services.AddDmsLocalization(config);
            AddDmsAuth(services, config);
        }

        public static IServiceCollection AddDmsAuth(this IServiceCollection services, IConfiguration config)
        {
            services.AddDmsAuthentication(config)
                    .AddDmsAuthorization(config); ;

            return services;
        }

        public static IServiceCollection AddDmsAuthentication(this IServiceCollection services, IConfiguration config)
        {
            services
                .AddAuthentication(IdentityServerAuthenticationDefaults.AuthenticationScheme)
                .AddJwtBearer(IdentityServerAuthenticationDefaults.AuthenticationScheme, options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.Authority = config["Identity:Url"];
                    options.Audience = config["Identity:ClientId"];
                    options.TokenValidationParameters = new()
                    {
                        ValidateAudience = false
                    };
                });

            return services;
        }

        public static IServiceCollection AddDmsAuthorization(this IServiceCollection services, IConfiguration config)
        {
            services.AddAuthorization();
            return services;
        }
    }
}
