using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Appointment.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Domain.Entities.Appointment>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Appointment> builder)
        {
            builder.HasIndex(x => x.Id).IsUnique();
            builder.Property(x => x.StartDate).IsRequired(true);
            builder.Property(x => x.EndDate).IsRequired(true);
            builder.Property(x => x.FirstName).HasMaxLength(128).IsRequired(true);
            builder.Property(x => x.LastName).HasMaxLength(128).IsRequired(true);
            builder.Property(x => x.MiddleName).HasMaxLength(128).IsRequired(true);
            builder.Property(x => x.AttandanceId).IsRequired(true);
            builder.Property(x => x.BirthDate).IsRequired(true);
            builder.Property(x => x.Details).HasMaxLength(2048);
            builder.Property(x => x.Email).HasMaxLength(64);
            builder.Property(x => x.PhoneNumber).HasMaxLength(32).IsRequired(true);
        }
    }
}
