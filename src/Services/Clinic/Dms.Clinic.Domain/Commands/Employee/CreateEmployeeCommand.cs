using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.Employee
{
    public sealed record CreateEmployeeCommand(
                                                string FirstName,
                                                string LastName,
                                                string MiddleName,
                                                DateTimeOffset BirthDate,
                                                Gender Gender,
                                                Guid ProfessionId) : ICommand<Guid>;
}
