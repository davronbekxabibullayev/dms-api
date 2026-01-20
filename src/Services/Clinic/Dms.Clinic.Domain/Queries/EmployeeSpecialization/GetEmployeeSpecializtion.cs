using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.EmployeeSpecialization
{
    public sealed record GetEmployeeSpecializtion(Guid Id) : IQuery<EmployeeSpecializationModel>;
}
