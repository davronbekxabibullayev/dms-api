using Dms.Common.Entities;

namespace Dms.Clinic.Domain.Entities
{
    public class Bank : Entity, IDeletable
    {
        public Bank()
        {
            Addresss = new HashSet<BankAddress>();
            Clinics = new HashSet<ClinicBank>();
            ClinicAccounts = new HashSet<ClinicBankAccount>();
        }
        public string Name { get; set; }
        public string MFI { get; set; }
        public string OKED { get; set; }
        public string OKONX { get; set; }
        public string INN { get; set; }
        public bool IsDeleted { get; set; } = false;
        public virtual ICollection<BankAddress> Addresss { get; set; }
        public virtual ICollection<ClinicBank> Clinics { get; set; }
        public virtual ICollection<ClinicBankAccount> ClinicAccounts { get; set; }
    }
}
