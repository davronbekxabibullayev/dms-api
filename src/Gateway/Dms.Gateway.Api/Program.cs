using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Provider.Polly;
using System.Net;

var builder = WebApplication.CreateBuilder(args);
builder.Host.ConfigureAppConfiguration(SetupConfiguration());

// Add services to the container.
builder.Services.AddOcelot()
                .AddPolly();

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("DmsCors",
        builder => builder
        .SetIsOriginAllowed((host) => true)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()
        );
});

var app = builder.Build();

app.UseRouting();
app.UseCors("DmsCors");
ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
app.UseAuthorization();
app.UseEndpoints(endpoints =>
{
    endpoints.MapGet("/", async context =>
    {
        await context.Response.WriteAsync("Gateway is working");
    });
});
await app.UseOcelot();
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
            .AddJsonFile($"ocelot.{env.EnvironmentName}.json", true, true)
            .AddEnvironmentVariables();
    };
}