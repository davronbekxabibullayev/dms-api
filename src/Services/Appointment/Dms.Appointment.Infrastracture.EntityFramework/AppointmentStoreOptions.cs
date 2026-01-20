using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Infrastracture.Persistance.EntityFramework
{
    public class AppointmentStoreOptions
    {
        //
        // Summary:
        //     Callback to configure the EF DbContext.
        //
        // Value:
        //     The configure database context.
        public Action<DbContextOptionsBuilder> ConfigureDbContext { get; set; }
    }
}
