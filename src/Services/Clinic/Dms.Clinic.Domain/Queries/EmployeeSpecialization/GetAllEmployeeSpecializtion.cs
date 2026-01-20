using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.EmployeeSpecialization
{
    public sealed record GetAllEmployeeSpecializtion : IQuery<IEnumerable<EmployeeSpecializationModel>>;
}
