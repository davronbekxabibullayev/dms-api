
using Dms.Clinic.Domain.Entities;
using Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations;
using Dms.Clinic.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework
{
    public class ClinicDbContext : DbContext, IDbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) { }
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
        public DbSet<EmployeeAddress> EmployeeAddresses { get; set; }
        public DbSet<Treatment> Treatments { get; set; }
        public DbSet<ClinicRoom> ClinicRooms { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new BankConfiguration());
            modelBuilder.ApplyConfiguration(new BankAddressConfiguration());
            modelBuilder.ApplyConfiguration(new ClinicAddressConfiguration());
            modelBuilder.ApplyConfiguration(new ClinicBankAccountConfiguration());
            modelBuilder.ApplyConfiguration(new ClinicBankConfiguration());
            modelBuilder.ApplyConfiguration(new ClinicConfiguration());
            modelBuilder.ApplyConfiguration(new ClinicEmployeeConfiguration());
            modelBuilder.ApplyConfiguration(new ClinicPatientConfiguration());
            modelBuilder.ApplyConfiguration(new ClinicRoomConfiguration());
            modelBuilder.ApplyConfiguration(new ClinicScheduleConfiguration());
            modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
            modelBuilder.ApplyConfiguration(new EmployeeSpecializationConfiguration());
            modelBuilder.ApplyConfiguration(new PartnerConfiguration());
            modelBuilder.ApplyConfiguration(new PatientAddressConfiguration());
            modelBuilder.ApplyConfiguration(new PatientConfiguraton());
            modelBuilder.ApplyConfiguration(new PatientToothConfiguration());
            modelBuilder.ApplyConfiguration(new ReceptConfiguration());
            modelBuilder.ApplyConfiguration(new ReceptDentalServiceConfiguration());
            modelBuilder.ApplyConfiguration(new TreatmentConfiguration());
            modelBuilder.ApplyConfiguration(new EmployeeAddressConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
