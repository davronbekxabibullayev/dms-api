using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Infrastracture.Persistance.EntityFramework
{
    public class WarehouseStoreOptions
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
