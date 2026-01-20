using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Models
{
    public record FullEmployeeModel(Guid Id,
        string FirstName,
        string LastName,
        string MiddleName,
        DateTimeOffset BirthDate,
        Gender Gender,
        string Email,
        string PhoneNumber,
        Guid CityId,
        string AddressLine1,
        string AddressLine2)
    {
        public string FullName => $"{FirstName} {LastName} {MiddleName}";
    };
}
