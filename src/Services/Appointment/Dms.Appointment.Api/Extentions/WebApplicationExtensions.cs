using Dms.Appointment.Api.Application.MappingProfiles;
using Dms.Clinic.Client.Extensions;
using Dms.Core.Extensions;
using Dms.Core.Middlewares;
using Serilog;
using System.Text.Json;

namespace Dms.Appointment.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddDmsAppointment(builder.Configuration);
            builder.Services.AddDmsCore(builder.Configuration);
            builder.Services.ConfigureIdentity();
            builder.Services.AddDmsCors("DmsAppointmentCors");
            builder.Services.AddDmsMediator();
            builder.Services.AddClinicHttpClient();
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new AppointmentProfile());
                config.AddProfile(new ScheduleProfile());
                config.AddProfile(new ScheduleOptionProfile());
                config.AddProfile(new ScheduleRestrictionProfile());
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
            app.UseCors("DmsAppointmentCors");
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dms.Appointment.Api v1"));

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