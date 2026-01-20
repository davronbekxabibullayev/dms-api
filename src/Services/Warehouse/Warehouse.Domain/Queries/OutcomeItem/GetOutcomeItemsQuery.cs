using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.OutcomeItem
{
    public record GetOutcomeItemsQuery : IQuery<IEnumerable<OutcomeItemModel>>;
}
