using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.ClinicDoctor
{
    public record GetClinicEmployee(Guid Id) : IQuery<ClinicEmployeeModel>;
}
