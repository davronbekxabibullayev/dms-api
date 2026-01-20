using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Country
{
    public sealed record GetCountriesQuery : IQuery<IEnumerable<CountryModel>>;
}
