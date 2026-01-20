using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class ClinicEmployeeConfiguration : IEntityTypeConfiguration<ClinicEmployee>
    {
        public void Configure(EntityTypeBuilder<ClinicEmployee> builder)
        {
            builder.Property("ClinicId");
            builder.Property("EmployeeId");
        }
    }
}
