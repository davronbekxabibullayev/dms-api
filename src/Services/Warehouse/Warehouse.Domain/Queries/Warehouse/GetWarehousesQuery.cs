using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.Warehouse
{
    public sealed record GetWarehousesQuery() : IQuery<IEnumerable<WarehouseModel>>;
}
