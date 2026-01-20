using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.DoctorSchedule
{
    public sealed record UpdateEmployeeScheduleCommand(Guid Id, Guid EmployeeId, Guid ScheduleId) : ICommand<Guid>;
}
