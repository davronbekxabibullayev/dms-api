using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class ReceptDentalServiceConfiguration : IEntityTypeConfiguration<ReceptDentalService>
    {
        public void Configure(EntityTypeBuilder<ReceptDentalService> builder)
        {
            builder.Property("ReceptId");
            builder.Property("DentalSeviceId").HasMaxLength(100).IsRequired();
            builder.Property("PatientToothId").IsRequired();
            builder.Property("Details").HasMaxLength(2048).IsRequired();
        }
    }
}
