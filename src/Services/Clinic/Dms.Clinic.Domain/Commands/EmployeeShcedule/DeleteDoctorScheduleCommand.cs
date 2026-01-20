using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.DoctorSchedule
{
    public sealed record DeleteEmployeeScheduleCommand(Guid Id) : ICommand<Guid>;
}
