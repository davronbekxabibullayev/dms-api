using Dms.Warehouse.Infrastracture.Persistance.EntityFramework;

namespace Dms.Warehouse.Api.Extentions
{
    public class WarehouseOptions
    {
        public WarehouseStoreOptions StoreOptions { get; set; } = new WarehouseStoreOptions();
    }
}
