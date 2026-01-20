using Microsoft.EntityFrameworkCore;

namespace Dms.Identity.Infrastracture.Options
{
    public class DmsIdentityStoreOptions
    {
        public Action<DbContextOptionsBuilder> ConfigureDbContext { get; set; }
    }
}
