using Dms.Common.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Common.Infrastructure.Persistance.EntityFramework.EntityConfigurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.Property("Name").HasMaxLength(256).IsRequired();
            builder.Property("NameUz").HasMaxLength(256).IsRequired();
            builder.Property("NameRu").HasMaxLength(256).IsRequired(false);
            builder.Property("NameKa").HasMaxLength(256).IsRequired(false);

            builder.Property("Code").HasMaxLength(100).IsRequired();
            builder.Property("RegionId");
            builder.Property("DigitCode").HasMaxLength(100).IsRequired(false);
            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.HasIndex(e => e.Id);
            builder.HasIndex(c => c.Code);
        }
    }
}
