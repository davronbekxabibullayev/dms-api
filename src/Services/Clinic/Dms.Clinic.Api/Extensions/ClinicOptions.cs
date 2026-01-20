using Dms.Clinic.Infrastracture.Persistance.EntityFramework;

namespace Dms.Clinic.Api.Extensions
{
    public record ClinicOptions
    {
        public ClinicStoreOptions StoreOptions { get; set; } = new ClinicStoreOptions();
    }
}
