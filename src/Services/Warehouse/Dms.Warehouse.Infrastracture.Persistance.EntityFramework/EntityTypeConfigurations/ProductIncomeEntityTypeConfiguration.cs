using Dms.Warehouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations
{
    public class ProductIncomeEntityTypeConfiguration : IEntityTypeConfiguration<Income>
    {
        public void Configure(EntityTypeBuilder<Income> builder)
        {
            builder.HasIndex(x => x.Id);

            builder.Property(x => x.Date).IsRequired();
            builder.Property(x => x.WarehouseId).IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
