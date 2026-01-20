using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.DentalService
{
    public sealed record SearchDentalServicesQuery(string Name) : IQuery<IEnumerable<DentalServiceModel>>
    {
    }
}
