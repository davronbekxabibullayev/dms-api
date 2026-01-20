using Dms.Common.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Common.Infrastructure.Persistance.EntityFramework.EntityConfigurations
{
    public class ToothConfiguration : IEntityTypeConfiguration<Tooth>
    {
        public void Configure(EntityTypeBuilder<Tooth> builder)
        {
            builder.Property("Name").HasMaxLength(256).IsRequired();
            builder.Property("Code").HasMaxLength(256).IsRequired();
            builder.Property("Type");
            builder.Property("Location").HasMaxLength(256).IsRequired();
            builder.Property("DefaultImageUrl").HasMaxLength(256).IsRequired(false);
            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.HasIndex(c => c.Code);
            builder.HasIndex(e => e.Id);
        }
    }
}
