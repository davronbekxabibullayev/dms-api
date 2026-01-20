using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.Income
{
    public record GetIncomeQuery(Guid Id) : IQuery<IncomeModel>;
}
