using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class TreatmentConfiguration : IEntityTypeConfiguration<Treatment>
    {
        public void Configure(EntityTypeBuilder<Treatment> builder)
        {
            builder.Property("PatientId").IsRequired();
            builder.Property("EmployeeId").IsRequired();
            builder.Property("Status");
            builder.HasQueryFilter(a => !a.IsDeleted);
        }
    }
}
