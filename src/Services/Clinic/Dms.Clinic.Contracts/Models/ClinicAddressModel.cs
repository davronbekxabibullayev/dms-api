namespace Dms.Clinic.Contracts.Models
{
    public record ClinicWithAddressRequest(Guid Id, Guid ClinicId, Guid AddressId);
}
