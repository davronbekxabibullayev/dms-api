using Dms.Common.Entities;

namespace Dms.Clinic.Domain.Entities
{
    public class ClinicSchedule : Entity
    {
        public Guid ClinicId { get; set; }
        public Guid ScheduleId { get; set; }
        public virtual Clinic Clinic { get; set; }
    }
}
