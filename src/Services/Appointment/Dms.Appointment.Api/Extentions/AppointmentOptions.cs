using Dms.Appointment.Infrastracture.Persistance.EntityFramework;

namespace Dms.Appointment.Api.Extentions
{
    public class AppointmentOptions
    {
        public AppointmentStoreOptions StoreOptions { get; set; } = new AppointmentStoreOptions();
    }
}
