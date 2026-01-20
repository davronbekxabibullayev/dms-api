using Dms.Common.Entities;

namespace Dms.Common.Domain.Entities
{
    public class ServiceCategory : LocalizableEntity, IDeletable
    {
        public ServiceCategory()
        {
            DentalServices = new HashSet<DentalService>();
        }
        public string Code { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ICollection<DentalService> DentalServices { get; set; }
    }
}
