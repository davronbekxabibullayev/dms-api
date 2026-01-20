using Dms.Payment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Payment.Infrastructure.EntityConfigurations
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.Property("ReceptId").HasMaxLength(100).IsRequired();
            builder.Property("Date").HasMaxLength(100).IsRequired();
            builder.Property("Price").HasMaxLength(100).IsRequired();
            builder.Property("EmployeeId").HasMaxLength(100).IsRequired();
            builder.Property("Discont").HasMaxLength(100).IsRequired();
            builder.Property("DiscontType").HasMaxLength(100).IsRequired();
            builder.Property("TotalPrice").HasMaxLength(100).IsRequired();

            builder.HasQueryFilter(x => x.IsDeleted);

        }
    }
}
