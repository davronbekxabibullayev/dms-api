using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework.EntityConfigurations
{
    public class ClinicConfiguration : IEntityTypeConfiguration<Domain.Entities.Clinic>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Clinic> builder)
        {
            builder.Property(a => a.Name).HasMaxLength(128).IsRequired();
            builder.Property(a => a.MFI).HasMaxLength(32).IsRequired();
            builder.Property(a => a.OKED).HasMaxLength(32).IsRequired();
            builder.Property(a => a.OKONX).HasMaxLength(32).IsRequired();
            builder.Property(a => a.INN).HasMaxLength(12).IsRequired();
            builder.Property(a => a.LogoUrl).HasMaxLength(128).IsRequired();
            builder.Property(a => a.ParentId).IsRequired(false);
            builder.HasQueryFilter(a => !a.IsDeleted);
            builder.HasIndex(a => a.Id);
        }
    }
}
