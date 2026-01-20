using Dms.Common.Extensions;
using Dms.Identity.Api.Extensions;
using Dms.Identity.Api.Infrastructure;
using Dms.Identity.Api.Infrastructure.Configuration;
using Dms.Identity.Infrastructure.Persistance.EntityFramework;
using IdentityServer4.EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Serilog;

Console.Title = "Identity";

var builder = WebApplication.CreateBuilder(args);

builder.Host.ConfigureAppConfiguration(SetupConfiguration());
builder.Host.UseSerilog(SetupSeriolog());

var app = builder
    .ConfigureServices()
    .ConfigurePipeline();


app.MigrateDbContext<PersistedGrantDbContext>((_, __) =>
{
    _.Database.Migrate();
});

app.MigrateDbContext<DmsIdentityDbContext>((context, services) =>
{
    context.Database.Migrate();
    new DmsIdentityDbContextSeed()
        .SeedAsync(context, services)
        .Wait();
});
app.MigrateDbContext<ConfigurationDbContext>((context, services) =>
{
    context.Database.Migrate();
    var configuration = services.GetService<IConfiguration>();
    new ConfigurationDbContextSeed()
        .SeedAsync(context, configuration)
        .Wait();
});
app.Run();


Action<HostBuilderContext, IConfigurationBuilder> SetupConfiguration()
{
    return (hostingContext, config) =>
    {
        var env = hostingContext.HostingEnvironment;
        config
            .SetBasePath(env.ContentRootPath)
            .AddJsonFile("appsettings.json", true, true)
            .AddJsonFile($"appsettings.{env.EnvironmentName}.json", true, true)
            .AddEnvironmentVariables();
    };
}

Action<HostBuilderContext, LoggerConfiguration> SetupSeriolog()
{
    return (hostingContext, config) =>
    {
        config
            .ReadFrom.Configuration(hostingContext.Configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .Enrich.WithProperty("Application", typeof(Program).Assembly.GetName().Name)
            .Enrich.WithProperty("Environment", hostingContext.HostingEnvironment);
    };
}
