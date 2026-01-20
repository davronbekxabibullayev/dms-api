using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Requests.PatientAddress
{
    public record CreatePatientAddressRequest(Guid CityId,
        string AddressLine1,
        string AddressLine2,
        AddressType AddressType)
    {
        public Guid? PatientId {  get; set; }
    }
}
