using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.Income
{
    public record GetIncomesQuery : IQuery<IEnumerable<IncomeModel>>;
}
