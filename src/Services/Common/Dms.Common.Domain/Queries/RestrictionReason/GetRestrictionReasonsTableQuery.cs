using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Domain.Queries.RestrictionReason
{
    public record GetRestrictionReasonsTableQuery(TableFilterModel Filter) : IQuery<TableDataResult>;
}
