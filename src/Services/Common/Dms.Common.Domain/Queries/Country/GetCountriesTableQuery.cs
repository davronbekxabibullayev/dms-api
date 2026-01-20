using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Domain.Queries.Country
{
    public sealed record GetCountriesTableQuery(TableFilterModel Filter) : IQuery<TableDataResult>;
}
