using Dms.Core.Extensions;
using Dms.Core.Middlewares;
using Dms.Warehouse.Api.Application.MappingProfiles;
using Serilog;
using System.Text.Json;

namespace Dms.Warehouse.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddDmsWarehouse(builder.Configuration);
            builder.Services.AddDmsCore(builder.Configuration);
            builder.Services.ConfigureIdentity();
            builder.Services.AddDmsCors("DmsWarehouseCors");
            builder.Services.AddDmsMediator();
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new ProductProfile());
                config.AddProfile(new ProductProviderProfile());
                config.AddProfile(new MeasurementUnitProfile());
                config.AddProfile(new ProductIncomeProfile());
                config.AddProfile(new ProductOutcomeProfile());
                config.AddProfile(new ProductIncomeItemProfile());
                config.AddProfile(new ProductOutcomeItemProfile());
                config.AddProfile(new SkuProfile());
                config.AddProfile(new WarehouseProfile());
            });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            return builder.Build();
        }

        public static WebApplication ConfigurePipeline(this WebApplication app)
        {
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseSerilogRequestLogging();
            app.UseDmsExceptionHandler();
            app.UseRouting();
            app.UseCors("DmsWarehouseCors");
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dms.Warehouse.Api v1"));

            //app.UseAuthentication();
            //app.UseAuthorization();
            app.UseDmsCore();
            app.UseMiddleware<GlobalMiddlewareErrorHander>();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            return app;
        }
    }
}