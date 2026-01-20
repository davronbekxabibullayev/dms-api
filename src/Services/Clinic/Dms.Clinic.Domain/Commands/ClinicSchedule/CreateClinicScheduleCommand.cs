using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicSchedule
{
    public sealed record CreateClinicScheduleCommand : ICommand<Guid>
    {
        public Guid ClinicId { get; init; }
        public Guid ScheduleId { get; init; }
    }
}
