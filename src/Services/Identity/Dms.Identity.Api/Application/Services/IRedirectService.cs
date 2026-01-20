namespace Dms.Identity.Api.Application.Services
{
    public interface IRedirectService
    {
        string ExtractRedirectUri(string url);
    }
}
