using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Payment.Domain.Entities
{
    public class Transaction : Entity
    {
        public Guid PatientId { get; set; }
        public double Amount { get; set; }
        public TransactionType Type { get; set; }
        public bool IsDeleted { get; set; }

    }
}
