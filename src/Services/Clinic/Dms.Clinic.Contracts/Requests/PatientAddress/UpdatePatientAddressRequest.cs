using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Requests.PatientAddress
{
    public record UpdatePatientAddressRequest(Guid Id,
        Guid CityId,
        Guid PatientId,
        string AddressLine1,
        string AddressLine2,
        AddressType AddressType);
}
