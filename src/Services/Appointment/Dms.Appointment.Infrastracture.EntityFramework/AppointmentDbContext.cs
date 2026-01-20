using Dms.Appointment.Domain.Entities;
using Dms.Appointment.Infrastracture.Persistance.EntityFramework.EntityConfigurations;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Appointment.Infrastructure.Persistance.EntityFramework.EntityConfigurations;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Infrastracture.Persistance.EntityFramework
{
    public class AppointmentDbContext : DbContext, IDbContext
    {
        public AppointmentDbContext(DbContextOptions<AppointmentDbContext> options)
            : base(options) { }

        public DbSet<Domain.Entities.Appointment> Appointments { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<ScheduleOption> ScheduleOptions { get; set; }
        public DbSet<ScheduleRestriction> ScheduleRestrictions { get; set; }
        public DbSet<ScheduleOptionDay> ScheduleOptionDays { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new AppointmentConfiguration());
            modelBuilder.ApplyConfiguration(new ScheduleOptionsConfiguration());
            modelBuilder.ApplyConfiguration(new ScheduleRestrictionConfiguration());
            modelBuilder.ApplyConfiguration(new ScheduleConfiguration());
            modelBuilder.ApplyConfiguration(new ScheduleOptionDayConfiguration());
        }
    }
}
