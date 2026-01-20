using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class PatientConfiguraton : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property("FirstName").HasMaxLength(100).IsRequired();
            builder.Property("LastName").HasMaxLength(100).IsRequired();
            builder.Property("MiddleName").HasMaxLength(100).IsRequired(false);
            builder.Property("BirthDate");
            builder.Property("Gender").IsRequired();
            builder.HasQueryFilter(a => !a.IsDeleted);
            builder.HasIndex(a => a.Id);
        }
    }
}
