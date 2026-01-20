using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class ClinicScheduleConfiguration : IEntityTypeConfiguration<ClinicSchedule>
    {
        public void Configure(EntityTypeBuilder<ClinicSchedule> builder)
        {
            builder.Property("ClinicId");
            builder.Property("ScheduleId");
        }
    }
}
