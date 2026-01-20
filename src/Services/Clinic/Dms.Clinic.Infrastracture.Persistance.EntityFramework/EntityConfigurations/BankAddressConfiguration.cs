using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class BankAddressConfiguration : IEntityTypeConfiguration<BankAddress>
    {
        public void Configure(EntityTypeBuilder<BankAddress> builder)
        {

            builder.Property("AddressLine1").HasMaxLength(256).IsRequired();
            builder.Property("AddressLine2").HasMaxLength(256);
            builder.Property("AddressType").IsRequired();
        }
    }
}