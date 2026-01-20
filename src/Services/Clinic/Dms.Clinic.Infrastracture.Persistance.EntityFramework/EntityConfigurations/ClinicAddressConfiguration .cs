using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class ClinicAddressConfiguration : IEntityTypeConfiguration<ClinicAddress>
    {
        public void Configure(EntityTypeBuilder<ClinicAddress> builder)
        {
            builder.Property("ClinicId");
            builder.Property("CityId").IsRequired();
            builder.Property("AddressLine1").HasMaxLength(256).IsRequired();
            builder.Property("AddressLine2").HasMaxLength(256).IsRequired();
            builder.Property("AddressType");
        }
    }
}