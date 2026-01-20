using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Country
{
    public sealed record SearchCodeCountriesQuery(string[] Codes) : IQuery<IEnumerable<CountryModel>>
    {
    }
}
