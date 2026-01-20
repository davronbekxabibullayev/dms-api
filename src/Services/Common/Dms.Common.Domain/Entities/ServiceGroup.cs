using Dms.Common.Entities;

namespace Dms.Common.Domain.Entities
{
    public class ServiceGroup : LocalizableEntity, IDeletable
    {
        public ServiceGroup()
        {
            DentalServiceGroups = new HashSet<DentalServiceGroup>();
        }
        public string Code { get; set; }
        public bool IsDeleted { get; set; }
        public ICollection<DentalServiceGroup> DentalServiceGroups { get; set; }
    }
}
