using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.EmployeeAddress
{
    public record DeleteEmployeeAddressCommand(Guid Id) : ICommand<bool>;
}
