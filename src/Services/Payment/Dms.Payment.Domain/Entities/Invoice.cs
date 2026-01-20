using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Payment.Domain.Entities
{
    public class Invoice : Entity, IDeletable
    {
        public Invoice()
        {
            Payments = new HashSet<Payment>();
        }
        public Guid ReceptId { get; set; }
        public DateTimeOffset Date { get; set; }
        public double Price { get; set; }
        public double EmployeeId { get; set; }
        public double Discont { get; set; }
        public TermType DiscontType { get; set; }
        public double TotalPrice { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<Payment> Payments { get; set; }
    }
}
