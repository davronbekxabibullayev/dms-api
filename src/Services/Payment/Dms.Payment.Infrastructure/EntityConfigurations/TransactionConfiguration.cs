using Dms.Payment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dms.Payment.Infrastructure.EntityConfigurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.Property("PatientId").HasMaxLength(100).IsRequired();
            builder.Property("Type").HasMaxLength(100).IsRequired();
            builder.Property("Amount").HasMaxLength(100).IsRequired();

            builder.HasQueryFilter(x => x.IsDeleted);

        }
    }
}
