using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Warehouse.Domain.Entities
{
    public class Outcome : Entity, IDeletable
    {
        public Outcome()
        {
            OutcomeItems = new HashSet<OutcomeItem>();
        }
        public DateTimeOffset Date { get; set; }
        public OutcomeStatus Status { get; set; }
        public bool IsDeleted { get; set; }

        public Guid WarehouseId { get; set; }
        public virtual Warehouse Warehouse { get; set; }

        public virtual ICollection<OutcomeItem> OutcomeItems { get; set; }
    }
}
