using Dms.Common.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Common.Infrastructure.Persistance.EntityFramework.EntityConfigurations
{
    public class DentalServiceGroupConfiguration : IEntityTypeConfiguration<DentalServiceGroup>
    {
        public void Configure(EntityTypeBuilder<DentalServiceGroup> builder)
        {
            builder.Property("DentalServiceId");
            builder.Property("ServiceGroupId");

            builder.HasIndex(e => e.Id);
        }
    }
}
