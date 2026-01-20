using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicEmployee
{
    public sealed record CreateClinicEmployeeCommand : ICommand<Guid>
    {
        public Guid ClinicId { get; init; }
        public Guid EmployeeId { get; init; }
    }
}
