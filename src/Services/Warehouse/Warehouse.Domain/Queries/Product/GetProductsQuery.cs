using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.Product
{
    public record GetProductsQuery : IQuery<IEnumerable<WareHouseModel>>;
}
