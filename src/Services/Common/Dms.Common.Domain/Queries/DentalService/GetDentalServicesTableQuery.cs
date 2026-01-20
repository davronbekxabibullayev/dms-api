using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Domain.Queries.DentalService
{
    public sealed record GetDentalServicesTableQuery(TableFilterModel Filter) : IQuery<TableDataResult>;
}
