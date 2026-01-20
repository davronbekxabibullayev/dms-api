using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Domain.Queries.Specialization
{
    public sealed record GetSpecializationsTableQuery(TableFilterModel Filter) : IQuery<TableDataResult>;

}
