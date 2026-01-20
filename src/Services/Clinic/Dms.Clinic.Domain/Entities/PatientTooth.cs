using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Entities
{
    public class PatientTooth : Entity
    {
        public Guid ToothId { get; set; }
        public Guid PatientId { get; set; }
        public State State { get; set; }
        public string ImageUrl { get; set; }

        public virtual Patient Patient { get; set; }
    }
}
