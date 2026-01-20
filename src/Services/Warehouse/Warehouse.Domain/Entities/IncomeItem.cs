using Dms.Common.Entities;

namespace Dms.Warehouse.Domain.Entities
{
    public class IncomeItem : Entity, IDeletable
    {
        public double Markup { get; set; }
        public bool IsDeleted { get; set; }

        public Guid SkuId { get; set; }
        public virtual Sku Sku { get; set; }

        public Guid IncomeId { get; set; }
        public virtual Income Income { get; set; }

        public Guid? ProductProviderId { get; set; }
        public virtual ProductProvider ProductProvider { get; set; }
    }
}
