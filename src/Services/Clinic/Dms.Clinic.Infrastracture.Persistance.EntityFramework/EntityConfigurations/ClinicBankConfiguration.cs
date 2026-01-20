using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class ClinicBankConfiguration : IEntityTypeConfiguration<ClinicBank>

    {
        public void Configure(EntityTypeBuilder<ClinicBank> builder)
        {
            builder.Property("ClinicId");
            builder.Property("BankId");
        }
    }
}
