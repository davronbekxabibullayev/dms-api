using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Payment.Api.Extensions
{
    public record PaymentOptions
    {
        public PaymentStoreOptions StoreOptions { get; set; } = new PaymentStoreOptions();
    }
}
