using Dms.Common.Entities;

namespace Dms.Clinic.Domain.Entities
{
    public class ReceptDentalService : Entity
    {
        public Guid ReceptId { get; set; }
        public Guid DentalSeviceId { get; set; }
        public Guid PatientToothId { get; set; }
        public string Details { get; set; }

        public virtual Recept Recept { get; set; }
        public virtual PatientTooth PatientTooth { get; set; }

    }
}
