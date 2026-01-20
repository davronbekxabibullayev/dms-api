using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.Employee
{
    public sealed record UpdateEmployeeCommand(
                                                Guid Id,
                                                string FirstName,
                                                string LastName,
                                                string MiddleName,
                                                Gender Gender,
                                                DateTimeOffset BirthDate,
                                                Guid ProfessionId) : ICommand<Guid>;
}
