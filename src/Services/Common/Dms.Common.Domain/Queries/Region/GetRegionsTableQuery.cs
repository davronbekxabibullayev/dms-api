using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Domain.Queries.Region
{
    public sealed record GetRegionsTableQuery(TableFilterModel Filter) : IQuery<TableDataResult>;
}
