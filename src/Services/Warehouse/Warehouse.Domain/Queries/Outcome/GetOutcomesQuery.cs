using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.Outcome
{
    public record GetOutcomesQuery : IQuery<IEnumerable<OutcomeModel>>;
}
