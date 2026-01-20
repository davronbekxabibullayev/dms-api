using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Dms.Localization.Extensions
{
    public static class ConfigurePipelineExtensions
    {
        public static void UseDmsLocalization(this IApplicationBuilder app)
        {
            IOptions<RequestLocalizationOptions> service = app.ApplicationServices.GetService<IOptions<RequestLocalizationOptions>>();
            app.UseRequestLocalization(service.Value);
        }
    }
}
