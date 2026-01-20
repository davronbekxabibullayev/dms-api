using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.Sku
{
    public sealed record UpdateSkuCommand(Guid Id,
        Guid ProductId,
        double Amount,
        double Price,
        Guid MeasureentUnitId) : ICommand<Guid>;
}
