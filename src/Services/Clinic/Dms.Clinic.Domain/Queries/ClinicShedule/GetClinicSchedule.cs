using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.ClinicShedule
{
    public sealed record GetClinicSchedule(Guid Id) : IQuery<ClinicScheduleModel>;
}
