using Dms.Core.Behaviours;
using Dms.Payment.Infrastructure.Persistance;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Dms.Payment.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDmsPayment(this IServiceCollection services, IConfiguration config)
        {
            services.AddDmsPayment(options =>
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

        private static IServiceCollection AddDmsPayment(this IServiceCollection services, Action<PaymentOptions> options)
        {
            var opt = new PaymentOptions();
            options?.Invoke(opt);

            services.AddDmsPayment(opt);

            return services;
        }

        private static IServiceCollection AddDmsPayment(this IServiceCollection services, PaymentOptions options)
        {
            services.AddSingleton(options);
            services.AddDmsPaymentStore(options.StoreOptions);

            return services;
        }

        private static IServiceCollection AddDmsPaymentStore(this IServiceCollection services, Action<PaymentStoreOptions> options)
        {
            var storeOptions = new PaymentStoreOptions();
            options?.Invoke(storeOptions);

            services.AddDmsPaymentStore(storeOptions);

            return services;
        }

        private static IServiceCollection AddDmsPaymentStore(this IServiceCollection services, PaymentStoreOptions options)
        {
            //TODO: Add application services

            services.AddDbContext<PaymentDbContext>(builder =>
            {
                options.ConfigureDbContext?.Invoke(builder);
            });

            services.AddScoped<PaymentDbContext>(); // ask from Otabek aka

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

