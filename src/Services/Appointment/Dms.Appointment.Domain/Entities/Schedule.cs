using Dms.Common.Entities;

namespace Dms.Appointment.Domain.Entities
{
    public class Schedule : Entity
    {
        public Schedule()
        {
            ScheduleOptions = new HashSet<ScheduleOption>();
            ScheduleRestrictions = new HashSet<ScheduleRestriction>();
        }
        public DateTimeOffset From { get; set; }
        public DateTimeOffset To { get; set; }
        public Guid OwnerId { get; set; }
        public int Duration { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<ScheduleOption> ScheduleOptions { get; set; }
        public virtual ICollection<ScheduleRestriction> ScheduleRestrictions { get; set; }
    }
}
