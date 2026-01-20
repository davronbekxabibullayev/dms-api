using Dms.Common.Entities;

namespace Dms.Clinic.Domain.Entities
{
    public class Clinic : Entity, IDeletable
    {
        public Clinic()
        {
            Addresss = new HashSet<ClinicAddress>();
            Banks = new HashSet<ClinicBank>();
            BankAccounts = new HashSet<ClinicBankAccount>();
            ClinicEmployees = new HashSet<ClinicEmployee>();
            ClinicSchedules = new HashSet<ClinicSchedule>();
            ClinicPatients = new HashSet<ClinicPatient>();

        }
        public string Name { get; set; }
        public string LogoUrl { get; set; }
        public string MFI { get; set; }
        public string OKED { get; set; }
        public string OKONX { get; set; }
        public string INN { get; set; }
        public Guid? ParentId { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ICollection<ClinicAddress> Addresss { get; set; }
        public virtual ICollection<ClinicBank> Banks { get; set; }
        public virtual ICollection<ClinicBankAccount> BankAccounts { get; set; }
        public virtual ICollection<ClinicEmployee> ClinicEmployees { get; set; }
        public virtual ICollection<ClinicSchedule> ClinicSchedules { get; set; }
        public virtual ICollection<ClinicPatient> ClinicPatients { get; set; }
    }
}
