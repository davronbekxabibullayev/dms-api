using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicEmployee
{
    public sealed record DeleteClinicEmployeeCommand(Guid Id) : ICommand<Guid>;
}
