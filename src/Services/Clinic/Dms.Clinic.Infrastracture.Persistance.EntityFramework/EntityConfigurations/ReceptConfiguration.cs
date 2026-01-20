using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    internal class ReceptConfiguration : IEntityTypeConfiguration<Recept>
    {
        public void Configure(EntityTypeBuilder<Recept> builder)
        {
            builder.Property("PatientId");
            builder.Property("ClinicId").IsRequired(false);
            builder.Property("TreatmentId").IsRequired(false);
            builder.Property("AppointmentId");
            builder.Property("Description").HasMaxLength(2048).IsRequired();
            builder.Property("Status").IsRequired();
            builder.HasQueryFilter(a => !a.IsDeleted);
            builder.Property("PartnerId").IsRequired(false);
        }
    }
}
