using Dms.Clinic.Infrastracture.Persistance.EntityFramework;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Core.Behaviours;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Dms.Clinic.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDmsClinic(this IServiceCollection services, IConfiguration config)
        {
            services.AddDmsClinic(options =>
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

        public static IServiceCollection AddDmsClinic(this IServiceCollection services, Action<ClinicOptions> options)
        {
            var opt = new ClinicOptions();
            options?.Invoke(opt);

            services.AddDmsClinic(opt);

            return services;
        }

        public static IServiceCollection AddDmsClinic(this IServiceCollection services, ClinicOptions options)
        {
            services.AddSingleton(options);
            services.AddDmsClinicStore(options.StoreOptions);

            return services;
        }

        public static IServiceCollection AddDmsClinicStore(this IServiceCollection services, Action<ClinicStoreOptions> options)
        {

            var storeOptions = new ClinicStoreOptions();
            options?.Invoke(storeOptions);

            services.AddDmsClinicStore(storeOptions);

            return services;
        }

        public static IServiceCollection AddDmsClinicStore(this IServiceCollection services, ClinicStoreOptions options)
        {
            //TODO: Add application services

            services.AddDbContext<ClinicDbContext>(builder =>
            {
                options.ConfigureDbContext?.Invoke(builder);
            });

            services.AddScoped<IDbContext, ClinicDbContext>();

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
