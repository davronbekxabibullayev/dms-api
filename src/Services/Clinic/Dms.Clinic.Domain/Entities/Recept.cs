using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Entities
{
    public class Recept : Entity, IDeletable
    {
        public Guid PatientId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? ClinicId { get; set; }
        public Guid? TreatmentId { get; set; }
        public Guid AppointmentId { get; set; }
        public string Description { get; set; }
        public double MomentPrice { get; set; }
        public ReceptStatus Status { get; set; }
        public DateTimeOffset Date { get; set; }
        public bool IsDeleted { get; set; } = false;
        public Guid? PartnerId { get; set; }

        public virtual Treatment Treatment { get; set; }
        public virtual Patient Patient { get; set; }
        public virtual Clinic Clinic { get; set; }
        public virtual Partner Partner { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
