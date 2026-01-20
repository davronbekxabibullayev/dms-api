using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Treatment
{
    public sealed record GetAllTreatmentByIsDeletedQuery(bool IsDeleted) : IQuery<IEnumerable<TreatmentModel>>;
}
