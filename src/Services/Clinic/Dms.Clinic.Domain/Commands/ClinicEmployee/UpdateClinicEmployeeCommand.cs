using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicEmployee
{
    public sealed record UpdateClinicEmployeeCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        public Guid ClinicId { get; init; }
        public Guid EmployeeId { get; init; }
    }
}
