using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Employee
{
    public sealed record GetAllEmployeeByProfessionIdQuery : IQuery<IEnumerable<EmployeeModel>>;
}
