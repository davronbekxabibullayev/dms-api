using Dms.Common.Entities;

namespace Dms.Warehouse.Domain.Entities
{
    public class WarehouseSku : Entity
    {
        public double CurrentStock { get; set; }

        public Guid WarehouseId { get; set; }
        public virtual Warehouse Warehouse { get; set; }

        public Guid SkuId { get; set; }
        public virtual Sku Sku { get; set; }
    }
}
