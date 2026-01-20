using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class ClinicBankAccountConfiguration : IEntityTypeConfiguration<ClinicBankAccount>
    {
        public void Configure(EntityTypeBuilder<ClinicBankAccount> builder)
        {
            builder.Property("Account").HasMaxLength(100).IsRequired();
            builder.Property("ClinicId").IsRequired();
            builder.Property("AccountType").IsRequired(false);
            builder.Property("BankId").IsRequired();
        }
    }
}
