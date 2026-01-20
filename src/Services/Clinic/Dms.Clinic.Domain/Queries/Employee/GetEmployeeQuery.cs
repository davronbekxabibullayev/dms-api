using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Employee
{
    public sealed record GetEmployeeQuery(Guid Id) : IQuery<EmployeeModel>;
}
