using Dms.Common.Entities;

namespace Dms.Appointment.Domain.Entities
{
    public class ScheduleRestriction : Entity
    {
        public DateTimeOffset From { get; set; }
        public DateTimeOffset To { get; set; }
        public Guid ScheduleId { get; set; }
        public Guid RestrictionReasonId { get; set; }

        public virtual Schedule Schedule { get; set; }
    }
}
