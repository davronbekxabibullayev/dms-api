using Dms.Core.Behaviours;
using Dms.Warehouse.Api.Extentions;
using Dms.Warehouse.Infrastracture.Persistance.EntityFramework;
using Dms.Warehouse.Infrastructure.Persistance;
using Dms.Warehouse.Infrastructure.Persistance.EntityFramework;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Dms.Warehouse.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDmsWarehouse(this IServiceCollection services, IConfiguration config)
        {
            services.AddDmsWarehouse(options =>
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

        private static IServiceCollection AddDmsWarehouse(this IServiceCollection services, Action<WarehouseOptions> options)
        {
            var opt = new WarehouseOptions();
            options?.Invoke(opt);

            services.AddDmsWarehouse(opt);

            return services;
        }

        private static IServiceCollection AddDmsWarehouse(this IServiceCollection services, WarehouseOptions options)
        {
            services.AddSingleton(options);
            services.AddDmsWarehouseStore(options.StoreOptions);

            return services;
        }

        private static IServiceCollection AddDmsWarehouseStore(this IServiceCollection services, Action<WarehouseStoreOptions> options)
        {
            var storeOptions = new WarehouseStoreOptions();
            options?.Invoke(storeOptions);

            services.AddDmsWarehouseStore(storeOptions);

            return services;
        }

        private static IServiceCollection AddDmsWarehouseStore(this IServiceCollection services, WarehouseStoreOptions options)
        {
            //TODO: Add application services

            services.AddDbContext<WarehouseDbContext>(builder =>
            {
                options.ConfigureDbContext?.Invoke(builder);
            });

            services.AddScoped<IDbContext, WarehouseDbContext>();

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
