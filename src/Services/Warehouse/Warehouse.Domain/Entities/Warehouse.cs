using Dms.Common.Entities;

namespace Dms.Warehouse.Domain.Entities
{
    public class Warehouse : LocalizableEntity, IDeletable
    {
        public Warehouse()
        {
            WarehouseSkues = new HashSet<WarehouseSku>();
        }
        public string Code { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<WarehouseSku> WarehouseSkues { get; set; }
    }
}
