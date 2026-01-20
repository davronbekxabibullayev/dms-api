using Dms.Appointment.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Api.Application.Queries.Schedule
{
    public sealed record GetSchedulesQuery : IQuery<IEnumerable<ScheduleModel>>;
}
