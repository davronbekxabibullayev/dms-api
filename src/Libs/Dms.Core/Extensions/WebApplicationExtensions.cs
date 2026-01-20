using Dms.Localization.Extensions;
using Microsoft.AspNetCore.Builder;

namespace Dms.Core.Extensions
{
    public static class WebApplicationExtensions
    {
        public static void UseDmsCore(this WebApplication app)
        {
            app.UseDmsLocalization();
        }
    }
}
