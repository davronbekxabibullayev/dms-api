using Dms.Warehouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations
{
    public class ProductOutcomeItemEntityTypeConfiguration : IEntityTypeConfiguration<OutcomeItem>
    {
        public void Configure(EntityTypeBuilder<OutcomeItem> builder)
        {
            builder.HasIndex(x => x.Id);

            builder.Property(x => x.SkuId).IsRequired();
            builder.Property(x => x.OutcomeId).IsRequired();
            builder.Property(x => x.SkuId).IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
