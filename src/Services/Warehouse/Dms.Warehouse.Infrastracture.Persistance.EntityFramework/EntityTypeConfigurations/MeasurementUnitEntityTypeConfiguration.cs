using Dms.Warehouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations
{
    public class MeasurementUnitEntityTypeConfiguration : IEntityTypeConfiguration<MeasurementUnit>
    {
        public void Configure(EntityTypeBuilder<MeasurementUnit> builder)
        {
            builder.HasIndex(x => x.Id);
            builder.HasIndex(x => x.Name);

            builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
            builder.Property(x => x.NameUz).HasMaxLength(256).IsRequired();
            builder.Property(x => x.NameKa).HasMaxLength(256).IsRequired();
            builder.Property(x => x.NameRu).HasMaxLength(256).IsRequired();
            builder.Property(x => x.ShortName).HasMaxLength(256).IsRequired();
            builder.Property(x => x.Multiplier).IsRequired();
            builder.Property(x => x.Type).IsRequired();
        }
    }
}
