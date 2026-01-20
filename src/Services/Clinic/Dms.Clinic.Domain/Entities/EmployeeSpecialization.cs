using Dms.Common.Entities;

namespace Dms.Clinic.Domain.Entities
{
    public class EmployeeSpecialization : Entity
    {

        public Guid EmployeeId { get; set; }
        public Guid SpecializationId { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
