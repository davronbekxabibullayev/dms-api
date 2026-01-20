using Dms.Identity.Infrastracture.Options;

namespace Dms.Identity.Api.Extensions
{
    public record DmsIdentityOptions
    {
        public DmsIdentityStoreOptions StoreOptions { get; set; } = new DmsIdentityStoreOptions();
    }
}
