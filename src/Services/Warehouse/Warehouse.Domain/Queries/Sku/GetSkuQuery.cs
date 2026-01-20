using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.Sku
{
    public sealed record GetSkuQuery(Guid Id) : IQuery<SkuModel>;
}
