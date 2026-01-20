using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Dms.Clinic.Infrastructure.Persistance
{
    public interface IDbContext
    {
        public DbSet<Bank> Banks { get; set; }
        public DbSet<BankAddress> BankAddresses { get; set; }
        public DbSet<Domain.Entities.Clinic> Clinics { get; set; }
        public DbSet<ClinicAddress> ClinicAddresses { get; set; }
        public DbSet<ClinicBank> ClinicBanks { get; set; }
        public DbSet<ClinicBankAccount> ClinicBankAccounts { get; set; }
        public DbSet<ClinicEmployee> ClinicEmployees { get; set; }
        public DbSet<ClinicPatient> ClinicPatients { get; set; }
        public DbSet<ClinicSchedule> ClinicSchedules { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeSchedule> EmployeeSchedules { get; set; }
        public DbSet<EmployeeSpecialization> EmployeeSpecializations { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PatientAddress> PatientAddresses { get; set; }
        public DbSet<PatientTooth> PatientTeeth { get; set; }
        public DbSet<Recept> Recepts { get; set; }
        public DbSet<ReceptDentalService> ReceptDentalServices { get; set; }
        public DbSet<Treatment> Treatments { get; set; }
        public DbSet<EmployeeAddress> EmployeeAddresses { get; set; }
        public DbSet<ClinicRoom> ClinicRooms { get; set; }


        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
