using Dms.Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class PartnerConfiguration : IEntityTypeConfiguration<Partner>
    {
        public void Configure(EntityTypeBuilder<Partner> builder)
        {
            builder.Property(a => a.FullName).IsRequired().HasMaxLength(132);
            builder.Property(a => a.ShortName).IsRequired().HasMaxLength(32);
            builder.HasQueryFilter(a => !a.IsDeleted);
            builder.HasIndex(a => a.Id);
        }
    }
}
