using Dms.Appointment.Api.Extentions;
using Dms.Appointment.Infrastracture.Persistance.EntityFramework;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Core.Behaviours;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Dms.Appointment.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDmsAppointment(this IServiceCollection services, IConfiguration config)
        {
            services.AddDmsAppointment(options =>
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

        private static IServiceCollection AddDmsAppointment(this IServiceCollection services, Action<AppointmentOptions> options)
        {
            var opt = new AppointmentOptions();
            options?.Invoke(opt);

            services.AddDmsAppointment(opt);

            return services;
        }

        private static IServiceCollection AddDmsAppointment(this IServiceCollection services, AppointmentOptions options)
        {
            services.AddSingleton(options);
            services.AddDmsAppointmentStore(options.StoreOptions);

            return services;
        }

        private static IServiceCollection AddDmsAppointmentStore(this IServiceCollection services, Action<AppointmentStoreOptions> options)
        {
            var storeOptions = new AppointmentStoreOptions();
            options?.Invoke(storeOptions);

            services.AddDmsAppointmentStore(storeOptions);

            return services;
        }

        private static IServiceCollection AddDmsAppointmentStore(this IServiceCollection services, AppointmentStoreOptions options)
        {
            //TODO: Add application services

            services.AddDbContext<AppointmentDbContext>(builder =>
            {
                options.ConfigureDbContext?.Invoke(builder);
            });

            services.AddScoped<IDbContext, AppointmentDbContext>();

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
