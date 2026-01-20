using Dms.Common.Entities;

namespace Dms.Clinic.Domain.Entities
{
    public class ClinicBank : Entity
    {
        public Guid ClinicId { get; set; }
        public Guid BankId { get; set; }
        public virtual Clinic Clinic { get; set; }
        public virtual Bank Bank { get; set; }
    }
}
