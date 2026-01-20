using Dms.Common.Api.Extensions;
using Dms.Common.Api.Infrastructure;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Serilog;

Console.Title = "Common";
var builder = WebApplication.CreateBuilder(args);

builder.Host.ConfigureAppConfiguration(SetupConfiguration());
builder.Host.UseSerilog(SetupSeriolog());

var app = builder
    .ConfigureServices()
    .ConfigurePipeline();

app.MigrateDbContext<CommonDbContext>((context, services) =>
{
    var env = services.GetService<IWebHostEnvironment>();
    var logger = services.GetService<ILogger<CommonDbContextSeed>>();
    context.Database.Migrate();
    new CommonDbContextSeed()
        .SeedAsync(context, env, services, logger)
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
