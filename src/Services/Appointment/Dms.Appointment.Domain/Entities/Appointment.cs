using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Appointment.Domain.Entities
{
    public class Appointment : Entity
    {
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public Guid? AppointantId { get; set; }
        public Guid AttandanceId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public DateTimeOffset BirthDate { get; set; }
        public Gender Gender { get; set; }
        public string FullName { get; set; }
        public string Details { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }
}
