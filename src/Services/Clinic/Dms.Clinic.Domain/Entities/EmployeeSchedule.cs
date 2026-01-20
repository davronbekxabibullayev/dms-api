using Dms.Common.Entities;

namespace Dms.Clinic.Domain.Entities
{
    public class EmployeeSchedule : Entity
    {
        public Guid EmployeeId { get; set; }
        public Guid ScheduleId { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
