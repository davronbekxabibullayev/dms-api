using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Entities
{
    public class ClinicBankAccount : Entity
    {

        public Guid ClinicId { get; set; }
        public Guid BankId { get; set; }
        public string Account { get; set; }
        public AccountType? AccountType { get; set; }

        public virtual Clinic Clinic { get; set; }
        public virtual Bank Bank { get; set; }
    }
}
