using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Entities
{
    public class PatientAddress : Entity
    {
        public Guid CityId { get; set; }
        public Guid PatientId { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public AddressType AddressType { get; set; }
        public bool IsActive { get; set; }

        public virtual Patient Patient { get; set; }
    }
}
