using Dms.Common.Extensions;
using Dms.Warehouse.Api.Extensions;
using Dms.Warehouse.Api.Infrastructure;
using Dms.Warehouse.Infrastructure.Persistance.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Serilog;

Console.Title = "Warehouse";

var builder = WebApplication.CreateBuilder(args);

builder.Host.ConfigureAppConfiguration(SetupConfiguration());
builder.Host.UseSerilog(SetupSeriolog());

var app = builder
    .ConfigureServices()
    .ConfigurePipeline();

app.MigrateDbContext<WarehouseDbContext>((context, services) =>
{
    context.Database.Migrate();
    new WarehouseDbContextSeed()
        .SeedAsync(context, services)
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