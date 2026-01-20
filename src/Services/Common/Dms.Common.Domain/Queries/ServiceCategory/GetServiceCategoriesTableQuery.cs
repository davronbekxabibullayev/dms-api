using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Domain.Queries.ServiceCategory
{
    public sealed record GetServiceCategoriesTableQuery(TableFilterModel Filter) : IQuery<TableDataResult>;

}
