using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Employee
{
    public sealed record GetAllEmployeeByNameQuery(string Name) : IQuery<IEnumerable<EmployeeModel>>
    {

    }
}
