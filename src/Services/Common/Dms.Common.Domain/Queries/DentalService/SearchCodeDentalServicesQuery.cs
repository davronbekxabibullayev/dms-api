using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.DentalService
{
    public sealed record SearchCodeDentalServicesQuery(string[] Codes) : IQuery<IEnumerable<DentalServiceModel>>
    {
    }
}
