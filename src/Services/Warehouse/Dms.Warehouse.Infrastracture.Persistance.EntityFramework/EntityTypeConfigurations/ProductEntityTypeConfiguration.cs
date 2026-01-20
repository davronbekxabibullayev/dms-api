using Dms.Warehouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations
{
    public class ProductEntityTypeConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasIndex(x => x.Id);
            builder.HasIndex(x => x.Barcode);
            builder.HasIndex(x => x.Name);

            builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
            builder.Property(x => x.NameUz).HasMaxLength(256).IsRequired();
            builder.Property(x => x.NameKa).HasMaxLength(256).IsRequired();
            builder.Property(x => x.NameRu).HasMaxLength(256).IsRequired();
            builder.Property(x => x.Barcode).HasMaxLength(128).IsRequired();
            builder.Property(x => x.MeasurementUnitId).IsRequired();
        }
    }
}
