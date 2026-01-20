using Dms.Clinic.Api.Application.MappingProfiles;
using Dms.Core.Extensions;
using Dms.Core.Middlewares;
using Serilog;
using System.Text.Json;

namespace Dms.Clinic.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddDmsClinic(builder.Configuration);
            builder.Services.AddDmsCore(builder.Configuration);
            builder.Services.ConfigureIdentity();
            builder.Services.AddDmsCors("DmsCommonCors");
            builder.Services.AddDmsMediator();

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                });
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new BankAddressProfile());
                config.AddProfile(new BankProfile());
                config.AddProfile(new ClinicAddressProfile());
                config.AddProfile(new ClinicProfile());
                config.AddProfile(new ClinicBankAccountProfile());
                config.AddProfile(new ClinicBankProfile());
                config.AddProfile(new ClinicEmployeeProfile());
                config.AddProfile(new ClinicPatientProfile());
                config.AddProfile(new ClinicScheduleProfile());
                config.AddProfile(new EmployeeProfile());
                config.AddProfile(new EmployeeScheduleProfile());
                config.AddProfile(new EmployeeSpecializationProfile());
                config.AddProfile(new PartnerProfile());
                config.AddProfile(new PatientToothProfile());
                config.AddProfile(new PatientAddressProfile());
                config.AddProfile(new PatientProfile());
                config.AddProfile(new ReceptProfile());
                config.AddProfile(new ReceptDentalServiceProfile());
                config.AddProfile(new TreatmentProfile());
                config.AddProfile(new ClinicRoomProfile());
            });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            return builder.Build();
        }

        public static WebApplication ConfigurePipeline(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseSerilogRequestLogging();
            app.UseDmsExceptionHandler();
            app.UseRouting();
            app.UseCors("DmsCommonCors");
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Eir.Mpi.Api v1"));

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