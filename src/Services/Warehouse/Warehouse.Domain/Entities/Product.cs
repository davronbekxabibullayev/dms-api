using Dms.Common.Entities;

namespace Dms.Warehouse.Domain.Entities
{
    public class Product : LocalizableEntity
    {
        public string Barcode { get; set; }
        public Guid MeasurementUnitId { get; set; }
        public virtual MeasurementUnit MeasurementUnit { get; set; }
    }
}
