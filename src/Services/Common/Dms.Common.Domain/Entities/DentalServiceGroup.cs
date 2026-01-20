using Dms.Common.Entities;

namespace Dms.Common.Domain.Entities
{
    public class DentalServiceGroup : Entity
    {
        public Guid DentalServiceId { get; set; }
        public Guid ServiceGroupId { get; set; }

        public virtual DentalService DentalService { get; set; }
        public virtual ServiceGroup ServiceGroup { get; set; }
    }
}
