using Dms.Common.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Common.Infrastructure.Persistance.EntityFramework.EntityConfigurations
{
    public class RegionConfiguration : IEntityTypeConfiguration<Region>
    {
        public void Configure(EntityTypeBuilder<Region> builder)
        {
            builder.Property("Name").HasMaxLength(256).IsRequired();
            builder.Property("NameUz").HasMaxLength(256).IsRequired();
            builder.Property("NameRu").HasMaxLength(256).IsRequired(false);
            builder.Property("NameKa").HasMaxLength(256).IsRequired(false);

            builder.Property("Code").HasMaxLength(100).IsRequired(false);
            builder.Property("DigitCode").HasMaxLength(100).IsRequired(false);
            builder.Property("CountryId");
            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.HasIndex(c => c.Code);
            builder.HasIndex(e => e.Id);
        }
    }
}
