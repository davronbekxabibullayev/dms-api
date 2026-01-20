using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.City
{
    public sealed record GetCitiesRegionQuery(Guid Id) : IQuery<IEnumerable<CityModel>>;
}
