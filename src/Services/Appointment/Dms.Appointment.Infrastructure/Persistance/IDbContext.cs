using Dms.Appointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Infrastructure.Persistance
{
    public interface IDbContext
    {
        public DbSet<Domain.Entities.Appointment> Appointments { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<ScheduleOption> ScheduleOptions { get; set; }
        public DbSet<ScheduleRestriction> ScheduleRestrictions { get; set; }
        public DbSet<ScheduleOptionDay> ScheduleOptionDays { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
