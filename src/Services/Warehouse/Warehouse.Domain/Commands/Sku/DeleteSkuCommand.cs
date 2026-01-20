using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.Sku
{
    public sealed record DeleteSkuCommand(Guid Id) : ICommand<bool>;
}
