using Dms.Appointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Dms.Appointment.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class ScheduleRestrictionConfiguration : IEntityTypeConfiguration<ScheduleRestriction>
    {
        public void Configure(EntityTypeBuilder<ScheduleRestriction> builder)
        {
            builder.HasIndex(x => x.Id).IsUnique();
            builder.Property(x => x.ScheduleId).IsRequired(true);
            builder.Property(x => x.From).IsRequired(true);
            builder.Property(x => x.To).IsRequired(true);
            builder.Property(x => x.RestrictionReasonId);

            builder.HasOne(x => x.Schedule)
                   .WithMany(x => x.ScheduleRestrictions)
                   .HasForeignKey(x => x.ScheduleId);
        }
    }
}
