using Dms.Warehouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations
{
    public class WarehouseSkuEntityTypeConfiguration : IEntityTypeConfiguration<WarehouseSku>
    {
        public void Configure(EntityTypeBuilder<WarehouseSku> builder)
        {
            builder.HasIndex(x => x.Id);

            builder.Property(x => x.SkuId).IsRequired();
            builder.Property(x => x.WarehouseId).IsRequired();
        }
    }
}
