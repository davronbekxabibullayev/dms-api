using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Entities
{
    public class Patient : Entity, IDeletable
    {
        public Patient()
        {
            PatientAddresses = new HashSet<PatientAddress>();
            Recepts = new HashSet<Recept>();
            PatientTooths = new HashSet<PatientTooth>();
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public DateTimeOffset BirthDate { get; set; }
        public Gender Gender { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ICollection<PatientAddress> PatientAddresses { get; set; }
        public virtual ICollection<Recept> Recepts { get; set; }
        public virtual ICollection<PatientTooth> PatientTooths { get; set; }
    }
}
