using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Requests.Patient
{
    public record CreatePatientRequest(string FirstName,
        string LastName,
        string MiddleName,
        DateTimeOffset BirthDate,
        Gender Gender,
        string Details,
        string Email,
        string PhoneNumber);
}
