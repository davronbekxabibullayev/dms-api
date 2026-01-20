using Dms.Appointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Appointment.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
    {
        public void Configure(EntityTypeBuilder<Schedule> builder)
        {
            builder.HasIndex(x => x.Id).IsUnique();
            builder.Property(x => x.OwnerId).IsRequired(true);
            builder.Property(x => x.From).IsRequired(true);
            builder.Property(x => x.To).IsRequired(true);
            builder.Property(x => x.IsActive).IsRequired(true);
        }
    }
}
