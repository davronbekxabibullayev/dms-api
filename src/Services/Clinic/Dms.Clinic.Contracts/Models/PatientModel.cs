using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Models
{
    public record PatientModel(Guid Id,
        string FirstName,
        string LastName,
        string MiddleName,
        DateTimeOffset BirthDate,
        Gender Gender,
        string Email,
        string PhoneNumber)
    {
        public string FullName => $"{LastName} {FirstName} {MiddleName}";
    };
}
