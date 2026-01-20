using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Clinic
{
    public sealed record GetByNameClinicQuery(string Name) : IQuery<IEnumerable<ClinicModel>>;
}
