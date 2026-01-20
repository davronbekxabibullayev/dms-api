using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class EmployeeSpecializationConfiguration : IEntityTypeConfiguration<EmployeeSpecialization>
    {
        public void Configure(EntityTypeBuilder<EmployeeSpecialization> builder)
        {
            builder.Property("EmployeeId");
            builder.Property("SpecializationId");
        }
    }
}
