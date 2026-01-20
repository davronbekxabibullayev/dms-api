using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Entities
{
    public class ClinicEmployee : Entity
    {
        public Guid ClinicId { get; set; }
        public Guid EmployeeId { get; set; }
        public TermType TermType { get; set; }
        public double TermValue { get; set; }


        public virtual Clinic Clinic { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
