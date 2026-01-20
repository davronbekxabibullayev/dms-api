using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    internal class EmployeeAddressConfiguration : IEntityTypeConfiguration<EmployeeAddress>
    {
        public void Configure(EntityTypeBuilder<EmployeeAddress> builder)
        {
            builder.Property("EmployeeId");
            builder.Property("CityId");
            builder.Property("AddressLine1").HasMaxLength(256).IsRequired();
            builder.Property("AddressLine2").HasMaxLength(256).IsRequired(false);
            builder.Property("AddressType");
        }
    }
}
