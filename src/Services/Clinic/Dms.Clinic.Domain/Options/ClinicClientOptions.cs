using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Dms.Clinic.Client.Options
{
    public class ClinicClientOptions
    {
        public string BaseUrl { get; internal set; }
    }

    public class ClinicClientOptionsValidator : IValidateOptions<ClinicClientOptions>
    {
        public ValidateOptionsResult Validate(string name, ClinicClientOptions options)
        {
            var result = ValidateOptionsResult.Success;
            if (options.BaseUrl == null)
            {
                result = ValidateOptionsResult.Fail("BaseUrl cannot be null");
            }
            return result;
        }
    }

    public class ConfigureClinicClientOptions : IConfigureOptions<ClinicClientOptions>
    {
        private readonly IConfiguration _configuration;
        public ConfigureClinicClientOptions(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public void Configure(ClinicClientOptions options)
        {
            options.BaseUrl = _configuration.GetSection("ClinicApi:baseUrl").Value;
        }
    }
}
