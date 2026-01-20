using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.City
{
    public sealed record SearchCodeCityQuery(string Code) : IQuery<CityModel>
    {
    }
}
