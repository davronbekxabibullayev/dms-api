using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Models
{
    public record EmployeeModel(Guid Id,
        string FirstName,
        string LastName,
        string MiddleName,
        DateTimeOffset BirthDate,
        Gender Gender,
        Guid? ProfessionId)
    {
        public string FullName => $"{FirstName} {LastName} {MiddleName}";
    };
}

