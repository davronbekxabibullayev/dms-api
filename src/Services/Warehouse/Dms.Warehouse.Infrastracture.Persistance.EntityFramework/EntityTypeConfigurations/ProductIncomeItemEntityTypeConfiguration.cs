using Dms.Warehouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations
{
    public class ProductIncomeItemEntityTypeConfiguration : IEntityTypeConfiguration<IncomeItem>
    {
        public void Configure(EntityTypeBuilder<IncomeItem> builder)
        {
            builder.HasIndex(x => x.Id);

            builder.Property(x => x.SkuId).IsRequired();
            builder.Property(x => x.IncomeId).IsRequired();
            builder.Property(x => x.SkuId).IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
