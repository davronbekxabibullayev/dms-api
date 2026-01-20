using Dms.Common.Entities;

namespace Dms.Clinic.Domain.Entities
{
    public class ClinicPatient : Entity
    {
        public Guid PatientId { get; set; }
        public Guid ClinicId { get; set; }
        public bool IsMinusAvialable { get; set; }
        public double Balance { get; set; }
        public virtual Clinic Clinic { get; set; }
        public virtual Patient Patient { get; set; }
    }

}
