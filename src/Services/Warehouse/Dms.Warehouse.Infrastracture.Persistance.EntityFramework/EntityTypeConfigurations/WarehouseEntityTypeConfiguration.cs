using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations
{
    public class WarehouseEntityTypeConfiguration : IEntityTypeConfiguration<Warehouse.Domain.Entities.Warehouse>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Warehouse> builder)
        {
            builder.HasIndex(x => x.Id);
            builder.HasIndex(x => x.Code);

            builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
            builder.Property(x => x.NameUz).HasMaxLength(256).IsRequired();
            builder.Property(x => x.NameKa).HasMaxLength(256).IsRequired();
            builder.Property(x => x.NameRu).HasMaxLength(256).IsRequired();
            builder.Property(x => x.Code).HasMaxLength(100).IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
