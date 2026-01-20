using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Entities
{
    public class BankAddress : Entity
    {
        public Guid BankId { get; set; }
        public Guid CityId { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public AddressType AddressType { get; set; }
        public virtual Bank Bank { get; set; }
    }
}