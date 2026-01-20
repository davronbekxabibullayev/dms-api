using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class PatientAddressConfiguration : IEntityTypeConfiguration<PatientAddress>
    {
        public void Configure(EntityTypeBuilder<PatientAddress> builder)
        {
            builder.Property("CityId").IsRequired();
            builder.Property("PatientId");
            builder.Property("AddressLine1").HasMaxLength(256).IsRequired();
            builder.Property("AddressLine2").HasMaxLength(256).IsRequired();
            builder.Property("AddressType");
        }
    }
}
