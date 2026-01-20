
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Infrastructure.Persistance.EntityFramework;
using Dms.Core.Behaviours;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Dms.Common.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDmsCommon(this IServiceCollection services, IConfiguration config)
        {
            services.AddDmsCommon(options =>
            {
                var connectionString = config["ConnectionStrings:DefaultConnection"];
                var migrationsAssembly = typeof(Program).GetTypeInfo().Assembly.GetName().Name;
                options.StoreOptions.ConfigureDbContext = builder
                    => builder.UseNpgsql(connectionString,
                          npgsqlOptionsAction: sqlOptions =>
                          {
                              sqlOptions.MigrationsAssembly(migrationsAssembly);
                          });
            });

            return services;
        }

        private static IServiceCollection AddDmsCommon(this IServiceCollection services, Action<CommonOptions> options)
        {
            var opt = new CommonOptions();
            options?.Invoke(opt);

            services.AddDmsCommon(opt);

            return services;
        }

        private static IServiceCollection AddDmsCommon(this IServiceCollection services, CommonOptions options)
        {
            services.AddSingleton(options);
            services.AddDmsCommonStore(options.StoreOptions);

            return services;
        }

        private static IServiceCollection AddDmsCommonStore(this IServiceCollection services, Action<CommonStoreOptions> options)
        {
            var storeOptions = new CommonStoreOptions();
            options?.Invoke(storeOptions);

            services.AddDmsCommonStore(storeOptions);

            return services;
        }

        private static IServiceCollection AddDmsCommonStore(this IServiceCollection services, CommonStoreOptions options)
        {
            //TODO: Add application services

            services.AddDbContext<CommonDbContext>(builder =>
            {
                options.ConfigureDbContext?.Invoke(builder);
            });

            services.AddScoped<IDbContext, CommonDbContext>();

            return services;
        }

        public static IServiceCollection ConfigureIdentity(this IServiceCollection services)
        {
            return services;
        }

        public static IServiceCollection AddDmsMediator(this IServiceCollection services)
        {
            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            });

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services;
        }

        public static IServiceCollection AddDmsCors(this IServiceCollection services, string policyName)
        {
            services.AddCors(builder =>
            {
                builder.AddPolicy(policyName, options =>
                    options
                        .SetIsOriginAllowed(_ => true)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials());
            });

            return services;
        }
    }
}
