using Dms.Core.Extensions;
using Dms.Core.Middlewares;
using Serilog;
using System.Text.Json;

namespace Dms.Payment.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddRazorPages();

            builder.Services.AddDmsPayment(builder.Configuration);
            builder.Services.AddDmsCore(builder.Configuration);
            builder.Services.ConfigureIdentity();//
            builder.Services.AddDmsCors("DmsPaymentCors");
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
            app.UseCors("DmsPaymentCors");
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dms.Payment.Api v1"));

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
