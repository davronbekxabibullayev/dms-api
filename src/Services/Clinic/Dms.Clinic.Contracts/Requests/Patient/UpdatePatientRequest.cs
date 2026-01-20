using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Requests.Patient
{
    public record UpdatePatientRequest(Guid Id,
        string FirstName,
        string LastName,
        string MiddleName,
        DateTimeOffset BirthDate,
        Gender Gender,
        string Email,
        string PhoneNumber);
}
