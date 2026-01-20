using Dms.Appointment.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Contracts.Application.Queries.Schedule
{
    public sealed record GetScheduleQuery(Guid ScheduleId) : IQuery<ScheduleModel>;
}
