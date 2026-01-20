using Dms.Appointment.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Api.Application.Queries.ScheduleOption
{
    public sealed record GetScheduleOptionQuery(Guid ScheduleOptionId) : IQuery<ScheduleOptionModel>;
}
