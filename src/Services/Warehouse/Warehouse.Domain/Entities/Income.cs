using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Warehouse.Domain.Entities
{
    public class Income : Entity, IDeletable
    {
        public Income()
        {
            IncomeItems = new HashSet<IncomeItem>();
        }
        public DateTimeOffset Date { get; set; }

        public IncomeStatus Status { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ICollection<IncomeItem> IncomeItems { get; set; }

        public Guid WarehouseId { get; set; }
        public virtual Warehouse Warehouse { get; set; }

        public Guid? ProductProviderId { get; set; }
        public virtual ProductProvider ProductProvider { get; set; }
    }
}
