using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.IncomeItem
{
    public record GetIncomeItemsQuery : IQuery<IEnumerable<IncomeItemModel>>;
}
