using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property("FirstName").HasMaxLength(60).IsRequired();
            builder.Property("LastName").HasMaxLength(60).IsRequired();
            builder.Property("MiddleName").HasMaxLength(60).IsRequired();
            builder.Property("ProfessionId");
            builder.HasQueryFilter(a => !a.IsDeleted);
            builder.HasIndex(a => a.Id);
        }
    }
}

