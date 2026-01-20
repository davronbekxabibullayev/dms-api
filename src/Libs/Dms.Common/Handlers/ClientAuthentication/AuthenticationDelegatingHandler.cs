using Microsoft.AspNetCore.Http;

namespace Dms.Common.Handlers.ClientAuthentication
{
    public class AuthenticationDelegatingHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthenticationDelegatingHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var hasAccessToken = _httpContextAccessor.HttpContext.Request.Headers.TryGetValue("Authorization", out var accessToken);
            if (hasAccessToken)
            {
                request.Headers.Add("Authorization", $"{accessToken}");
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
