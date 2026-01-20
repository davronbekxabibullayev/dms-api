using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Region
{
    public sealed record SearchRegionsQuery(string Name) : IQuery<IEnumerable<RegionModel>>
    {
    }
}
