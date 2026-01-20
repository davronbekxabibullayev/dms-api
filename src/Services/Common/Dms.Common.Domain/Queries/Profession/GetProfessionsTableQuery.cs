using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Domain.Queries.Profession
{
    public sealed record GetProfessionsTableQuery(TableFilterModel Filter) : IQuery<TableDataResult>;


}
