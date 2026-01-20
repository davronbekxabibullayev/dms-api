using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.ProductProvider
{
    public record GetProductProvidersQuery : IQuery<IEnumerable<ProductProviderModel>>;
}
