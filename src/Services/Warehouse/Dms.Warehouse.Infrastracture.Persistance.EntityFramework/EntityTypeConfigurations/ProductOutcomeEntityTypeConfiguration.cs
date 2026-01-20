using Dms.Warehouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations
{
    public class ProductOutcomeEntityTypeConfiguration : IEntityTypeConfiguration<Outcome>
    {
        public void Configure(EntityTypeBuilder<Outcome> builder)
        {
            builder.HasIndex(x => x.Id);

            builder.Property(x => x.Date).IsRequired();
            builder.Property(x => x.WarehouseId).IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
