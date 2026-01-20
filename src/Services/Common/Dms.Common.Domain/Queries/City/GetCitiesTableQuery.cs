using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Domain.Queries.City
{
    public sealed record GetCitiesTableQuery(TableFilterModel Filter) : IQuery<TableDataResult>;
}
