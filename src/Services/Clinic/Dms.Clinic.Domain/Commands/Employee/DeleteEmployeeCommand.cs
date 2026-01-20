using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Employee
{
    public sealed record DeleteEmployeeCommand(Guid Id) : ICommand<bool>;
}
