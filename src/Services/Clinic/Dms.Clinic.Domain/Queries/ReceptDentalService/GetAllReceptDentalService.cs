using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.ReceptDentalService
{
    public sealed record GetAllReceptDentalService : IQuery<IEnumerable<ReceptDentalServiceModel>>;
}
