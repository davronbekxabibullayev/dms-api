using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Queries.Treatment
{
    public sealed record GetAllTreatmentByStatusQuery(ReceptStatus Status) : IQuery<IEnumerable<TreatmentModel>>;
}
