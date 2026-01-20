using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.DoctorSchedule
{
    public sealed record CreateEmployeeScheduleCommand : ICommand<Guid>
    {
        public Guid EmployeeId { get; init; }
        public Guid ScheduleId { get; init; }
    }
}
