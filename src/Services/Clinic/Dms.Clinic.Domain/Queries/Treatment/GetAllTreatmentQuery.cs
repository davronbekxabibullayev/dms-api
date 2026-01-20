using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Treatment
{
    public sealed record GetAllTreatmentQuery : IQuery<IEnumerable<TreatmentModel>>;
}
