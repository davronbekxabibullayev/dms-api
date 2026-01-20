using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Infrastracture.Persistance.EntityFramework
{
    public class ClinicStoreOptions
    {
        public Action<DbContextOptionsBuilder> ConfigureDbContext { get; set; }
    }
}
