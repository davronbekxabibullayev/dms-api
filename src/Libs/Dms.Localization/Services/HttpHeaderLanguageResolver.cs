using Dms.Localization.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Dms.Localization.Services
{
    public class HttpHeaderLanguageResolver : ILanguageResolver
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public HttpHeaderLanguageResolver(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public string GetLanguageCode()
        {
            return _contextAccessor.HttpContext.Request.GetTypedHeaders().AcceptLanguage.FirstOrDefault()?.Value.Value;
        }
    }
}
