using Dms.Appointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Appointment.Infrastructure.Persistance.EntityFramework.EntityConfigurations
{
    public class ScheduleOptionDayConfiguration : IEntityTypeConfiguration<ScheduleOptionDay>
    {
        public void Configure(EntityTypeBuilder<ScheduleOptionDay> builder)
        {
            builder.Property(x => x.ScheduleOptionId);
        }
    }
}
