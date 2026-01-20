using Microsoft.EntityFrameworkCore;

namespace Dms.Payment.Infrastructure.Persistance
{
    public class PaymentStoreOptions
    {
        public Action<DbContextOptionsBuilder> ConfigureDbContext { get; set; }
    }
}
