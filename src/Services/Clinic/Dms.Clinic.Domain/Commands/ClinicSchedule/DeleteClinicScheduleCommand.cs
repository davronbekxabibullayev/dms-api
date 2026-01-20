using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicSchedule
{
    public sealed record DeleteClinicScheduleCommand(Guid Id) : ICommand<Guid>;
}
