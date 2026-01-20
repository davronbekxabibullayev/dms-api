using Dms.Common.Entities;

namespace Dms.Warehouse.Domain.Entities
{
    public class Sku : Entity, IDeletable
    {
        public Sku()
        {
            WarehouseSkues = new HashSet<WarehouseSku>();
        }
        public Guid ProductId { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }
        public string Number { get; set; }
        public bool IsDeleted { get; set; }

        public Guid MeasurementUnitId { get; set; }
        public virtual MeasurementUnit MeasurementUnit { get; set; }

        public virtual ICollection<WarehouseSku> WarehouseSkues { get; set; }
    }
}
