using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Domain.Queries.Diagnose
{
    public sealed record GetDiagnossesTableQuery(TableFilterModel Filter) : IQuery<TableDataResult>;
}
