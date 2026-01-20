using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Payment.Infrastructure.EntityConfigurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Domain.Entities.Payment>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Payment> builder)
        {
            builder.Property("Amount").HasMaxLength(100).IsRequired();
            builder.Property("InvoiceId").HasMaxLength(100).IsRequired();
            builder.Property("Date").HasMaxLength(100).IsRequired();
            builder.Property("Type").HasMaxLength(100).IsRequired();
            builder.Property("Description").HasMaxLength(2048).IsRequired();
            builder.Property("Basis").HasMaxLength(100).IsRequired();
            builder.Property("Amount").HasMaxLength(100).IsRequired();

            builder.HasQueryFilter(x => x.IsDeleted);

        }
    }
}
