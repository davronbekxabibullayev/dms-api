using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    internal class PatientToothConfiguration : IEntityTypeConfiguration<PatientTooth>
    {
        public void Configure(EntityTypeBuilder<PatientTooth> builder)
        {
            builder.Property("PatientId");
            builder.Property("State");
            builder.Property("ToothId").IsRequired();
            builder.Property("ImageUrl").HasMaxLength(256).IsRequired();
        }
    }
}
