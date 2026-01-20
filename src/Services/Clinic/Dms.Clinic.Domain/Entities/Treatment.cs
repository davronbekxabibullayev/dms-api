using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Entities
{
    public class Treatment : Entity, IDeletable
    {
        public Treatment()
        {
            Recepts = new HashSet<Recept>();
        }
        public Guid PatientId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTimeOffset From { get; set; }
        public DateTimeOffset To { get; set; }
        public ReceptStatus Status { get; set; }
        public double? TotalMomentPrice { get; set; }
        public bool IsDeleted { get; set; } = false;


        public virtual ICollection<Recept> Recepts { get; set; }
        public virtual Patient Patient { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
