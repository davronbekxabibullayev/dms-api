using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicSchedule
{
    public sealed record UpdateClinicScheduleCommand(Guid Id, Guid ClinicId, Guid ScheduleId) : ICommand<Guid>;
}
