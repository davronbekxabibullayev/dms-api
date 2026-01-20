using Dms.Common.Entities;

namespace Dms.Appointment.Domain.Entities
{
    public class ScheduleOption : Entity
    {
        public ScheduleOption()
        {
            ScheduleOptionDays = new HashSet<ScheduleOptionDay>();
        }
        public TimeSpan BeginTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public Guid ScheduleId { get; set; }
        public virtual ICollection<ScheduleOptionDay> ScheduleOptionDays { get; set; }
        public Schedule Schedule { get; set; }
    }
}
