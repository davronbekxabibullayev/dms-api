using Dms.Core.Services;
using Dms.Identity.Api.Application.Services;
using Dms.Identity.Domain.Models;
using Dms.Identity.Infrastructure.Persistance.EntityFramework;
using IdentityServer4.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using static IdentityServer4.IdentityServerConstants;

namespace Dms.Identity.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDmsIdentityDataStore(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<DmsIdentityDbContext>(options =>
                    options.UseNpgsql(configuration["ConnectionStrings:DefaultConnection"],
                    npgsqlOptionsAction: sqlOptions =>
                    {
                        sqlOptions.MigrationsAssembly(typeof(Program).GetTypeInfo().Assembly.GetName().Name);
                        //Configuring Connection Resiliency: https://docs.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency
                        sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(30), errorCodesToAdd: null);
                    }));

            return services;
        }

        public static IServiceCollection AddDmsIdentityStore(this IServiceCollection services)
        {
            services.AddIdentity<User, Role>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 0;
                options.Password.RequireUppercase = false;
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
            })
               .AddEntityFrameworkStores<DmsIdentityDbContext>()
               .AddDefaultTokenProviders();

            return services;
        }

        public static IServiceCollection AddDmsAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOidcStateDataFormatterCache();

            services.AddDataProtection()
                    .SetApplicationName("DMS")
                    .PersistKeysToDbContext<DmsIdentityDbContext>();

            var authBuilder = services
                .AddAuthentication()
                .AddLocalApi();

            services.AddAuthorization(options =>
            {
                options.AddPolicy(LocalApi.PolicyName, policy =>
                {
                    policy.AddAuthenticationSchemes(LocalApi.AuthenticationScheme);
                    policy.RequireAuthenticatedUser();
                });
            });

            return services;
        }

        public static IServiceCollection AddDmsIdentityServer(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddIdentityServer(options =>
                {
                    options.Events.RaiseErrorEvents = true;
                    options.Events.RaiseFailureEvents = true;
                    options.Events.RaiseInformationEvents = true;
                    options.Events.RaiseSuccessEvents = true;
                })

                //.AddSigningCredential(Certificate.Get())
                .AddDeveloperSigningCredential()
                .AddAspNetIdentity<User>()
                .AddConfigurationStore(options =>
                {
                    var connectionString = configuration["ConnectionStrings:DefaultConnection"];
                    var migrationsAssembly = typeof(Program).GetTypeInfo().Assembly.GetName().Name;
                    options.ConfigureDbContext = builder => builder.UseNpgsql(connectionString,
                        npgsqlOptionsAction: sqlOptions =>
                        {
                            sqlOptions.MigrationsAssembly(migrationsAssembly);
                            //Configuring Connection Resiliency: https://docs.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency
                            sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(30), errorCodesToAdd: null);
                        });
                })
                .AddOperationalStore(options =>
                {
                    var connectionString = configuration["ConnectionStrings:DefaultConnection"];
                    var migrationsAssembly = typeof(Program).GetTypeInfo().Assembly.GetName().Name;
                    options.ConfigureDbContext = builder => builder.UseNpgsql(connectionString,
                        npgsqlOptionsAction: sqlOptions =>
                        {
                            sqlOptions.MigrationsAssembly(migrationsAssembly);
                            //Configuring Connection Resiliency: https://docs.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency
                            sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(30), errorCodesToAdd: null);
                        });
                });

            //services.AddTransient<ITokenValidator, TokenValidator>();
            return services;
        }

        public static IServiceCollection AddDmsIdentityCors(this IServiceCollection services, string policyName)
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

        public static IServiceCollection AddUdsServices(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddTransient<IRedirectService, RedirectService>();
            services.AddTransient<IProfileService, ProfileService>();
            services.AddScoped<IUserResolver, UserResolver>();
            services.AddScoped<IWorkContext, WorkContext>();

            return services;
        }
    }
}
