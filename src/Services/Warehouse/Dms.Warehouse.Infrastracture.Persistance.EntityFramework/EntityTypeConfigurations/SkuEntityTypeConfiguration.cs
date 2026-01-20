using Dms.Warehouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations
{
    public class SkuEntityTypeConfiguration : IEntityTypeConfiguration<Sku>
    {
        public void Configure(EntityTypeBuilder<Sku> builder)
        {
            builder.HasIndex(x => x.Number);

            builder.Property(x => x.ProductId).IsRequired();
            builder.Property(x => x.Price).IsRequired();
            builder.Property(x => x.Amount).IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
