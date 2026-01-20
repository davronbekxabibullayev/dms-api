using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Domain.Queries.ServiceGroup
{
    public sealed record GetServiceGroupsTableQuery(TableFilterModel Filter) : IQuery<TableDataResult>;
}
