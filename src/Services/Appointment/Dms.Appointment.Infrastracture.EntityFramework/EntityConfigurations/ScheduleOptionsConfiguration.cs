using Dms.Appointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Appointment.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class ScheduleOptionsConfiguration : IEntityTypeConfiguration<ScheduleOption>
    {
        public void Configure(EntityTypeBuilder<ScheduleOption> builder)
        {
            builder.HasIndex(x => x.Id).IsUnique();
            builder.Property(x => x.ScheduleId).IsRequired(true);
            builder.Property(x => x.BeginTime).IsRequired(true);
            builder.Property(x => x.EndTime).IsRequired(true);

            builder.HasOne(x => x.Schedule)
                   .WithMany(x => x.ScheduleOptions)
                   .HasForeignKey(x => x.ScheduleId);
        }
    }
}
