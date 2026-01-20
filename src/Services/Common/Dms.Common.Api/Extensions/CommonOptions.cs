using Dms.Common.Infrastructure.Persistance.EntityFramework;

namespace Dms.Common.Api.Extensions
{
    public record CommonOptions
    {
        public CommonStoreOptions StoreOptions { get; set; } = new CommonStoreOptions();
    }
}
