using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.EmployeeSchedule
{
    public sealed record GetEmployeeSchedule(Guid Id) : IQuery<EmployeeScheduleModel>;
}
