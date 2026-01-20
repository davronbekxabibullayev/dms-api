using Dms.Appointment.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Api.Application.Queries.ScheduleRestriction
{
    public sealed record GetScheduleRestrictionQuery(Guid ScheduleRestrictionId) : IQuery<ScheduleRestrictionModel>;
}
