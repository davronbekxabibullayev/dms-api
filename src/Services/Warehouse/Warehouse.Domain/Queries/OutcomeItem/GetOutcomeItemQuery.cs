using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.OutcomeItem
{
    public record GetOutcomeItemQuery(Guid Id) : IQuery<OutcomeItemModel>;
}
