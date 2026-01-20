using Dms.Common.Entities;

namespace Dms.Warehouse.Domain.Entities
{
    public class OutcomeItem : Entity, IDeletable
    {
        public bool IsDeleted { get; set; }

        public Guid SkuId { get; set; }
        public virtual Sku Sku { get; set; }

        public Guid OutcomeId { get; set; }
        public virtual Outcome Outcome { get; set; }

        public Guid? ProductProviderId { get; set; }
        public virtual ProductProvider ProductProvider { get; set; }
    }
}
