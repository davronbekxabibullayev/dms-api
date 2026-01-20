using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Payment.Domain.Entities
{
    public class Payment : Entity, IDeletable
    {
        public double Amount { get; set; }
        public Guid InvoiceId { get; set; }
        public DateTimeOffset Date { get; set; }
        public PaymentType Type { get; set; }
        public string Description { get; set; }
        public string Basis { get; set; }
        public bool IsDeleted { get; set; }

        public virtual Invoice Invoice { get; set; }
    }
}
