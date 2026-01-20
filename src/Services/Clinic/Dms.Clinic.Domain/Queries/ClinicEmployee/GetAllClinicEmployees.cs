using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.ClinicDoctor
{
    public record GetAllClinicEmployees : IQuery<IEnumerable<ClinicEmployeeModel>>;
}
