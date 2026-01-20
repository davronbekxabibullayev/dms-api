using Dms.Common.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Common.Infrastructure.Persistance.EntityFramework.EntityConfigurations
{
    public class DiagnoseConfiguration : IEntityTypeConfiguration<Diagnose>
    {
        public void Configure(EntityTypeBuilder<Diagnose> builder)
        {
            builder.Property("Name").HasMaxLength(256).IsRequired();
            builder.Property("NameUz").HasMaxLength(256).IsRequired();
            builder.Property("NameRu").HasMaxLength(256).IsRequired(false);
            builder.Property("NameKa").HasMaxLength(256).IsRequired(false);
            builder.Property("Description").HasMaxLength(256).IsRequired(false);
            builder.Property("Code").HasMaxLength(32).IsRequired();
            builder.Property("FullCode").HasMaxLength(32).IsRequired();
            builder.Property("ParentId").IsRequired(false);
            builder.HasQueryFilter(x => !x.IsDeleted);


            builder.HasIndex(e => e.Id);
            builder.HasIndex(c => c.Code);
            builder.HasIndex(c => c.FullCode);
        }
    }
}
