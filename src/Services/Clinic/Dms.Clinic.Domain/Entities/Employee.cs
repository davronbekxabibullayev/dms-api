using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Entities
{
    public class Employee : Entity, IDeletable
    {
        public Employee()
        {
            Specializations = new HashSet<EmployeeSpecialization>();
            Schedules = new HashSet<EmployeeSchedule>();

        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTimeOffset BirthDate { get; set; }
        public Gender Gender { get; set; }
        public Guid? ProfessionId { get; set; }
        public virtual ICollection<EmployeeSpecialization> Specializations { get; set; }
        public virtual ICollection<EmployeeSchedule> Schedules { get; set; }
    }
}
