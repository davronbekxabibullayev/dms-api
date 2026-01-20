using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Clinic
{
    public record GetClinicQuery(Guid Id) : IQuery<ClinicModel>;
}
