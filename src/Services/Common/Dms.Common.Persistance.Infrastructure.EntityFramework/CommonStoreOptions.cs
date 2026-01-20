using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Infrastructure.Persistance.EntityFramework
{
    public class CommonStoreOptions
    {
        //
        // Summary:
        //     Callback to configure the EF DbContext.
        //
        // Value:
        //     The configure database context.
        public Action<DbContextOptionsBuilder> ConfigureDbContext { get; set; }
    }
}
