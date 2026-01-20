using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Models
{
    public record PatientAddressModel(Guid Id,
        Guid PatientId,
        Guid CityId,
        string AddresLine1,
        string AddressLine2,
        bool IsActive,
        AddressType AddressType);
}
