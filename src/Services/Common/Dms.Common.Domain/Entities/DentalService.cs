using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Common.Domain.Entities
{
    public class DentalService : LocalizableEntity, IDeletable
    {
        public DentalService()
        {
            DentalServiceGroups = new HashSet<DentalServiceGroup>();
            DentalServicePrices = new HashSet<Price>();
        }
        public string Code { get; set; }
        public bool IsDeleted { get; set; }
        public string Description { get; set; }
        public Guid ServiceCategoryId { get; set; }
        public DentalServiceType ServiceType { get; set; }
        public virtual ServiceCategory ServiceCategory { get; set; }
        public virtual ICollection<DentalServiceGroup> DentalServiceGroups { get; set; }
        public virtual ICollection<Price> DentalServicePrices { get; set; }
    }
}
