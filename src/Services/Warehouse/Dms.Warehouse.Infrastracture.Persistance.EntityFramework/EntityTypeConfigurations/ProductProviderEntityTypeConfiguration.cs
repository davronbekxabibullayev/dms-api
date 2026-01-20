using Dms.Warehouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations
{
    public class ProductProviderEntityTypeConfiguration : IEntityTypeConfiguration<ProductProvider>
    {
        public void Configure(EntityTypeBuilder<ProductProvider> builder)
        {
            builder.HasIndex(x => x.Id);

            builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
            builder.Property(x => x.Code).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Details).HasMaxLength(1024).IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
