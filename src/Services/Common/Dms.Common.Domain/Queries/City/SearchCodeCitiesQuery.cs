using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.City
{
    public sealed record SearchCodeCitiesQuery(string[] Codes) : IQuery<IEnumerable<CityModel>>
    {
    }
}
