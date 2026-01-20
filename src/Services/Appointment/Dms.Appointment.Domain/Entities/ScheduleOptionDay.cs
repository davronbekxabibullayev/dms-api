using Dms.Common.Entities;

namespace Dms.Appointment.Domain.Entities
{
    public class ScheduleOptionDay : Entity
    {
        public Guid ScheduleOptionId { get; set; }
        public virtual ScheduleOption ScheduleOption { get; set; }
        public DayOfWeek WeekDay { get; set; }
    }
}
